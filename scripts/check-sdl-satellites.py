#!/usr/bin/env python3
"""Audit SDL3_image, SDL3_ttf, and SDL3_mixer bindings against pinned headers and run C ABI checks.

Checks:
1. Header declaration coverage: every exported IMG_*, TTF_*, MIX_* function is bound and referenced
   by managed code, matching the reviewed audit manifests under audit/.
2. P/Invoke signature parity (including callback function-pointer shapes) against the C headers.
3. Compiled C ABI probe checking struct sizes, field offsets, enum sizes, and string/numeric constants.
"""
import argparse
import collections
import hashlib
import json
import pathlib
import re
import subprocess
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[1]

SATELLITES = [
    dict(
        name='SDL3_image',
        prefix='IMG_',
        version_prefix='SDL_IMAGE_',
        expected_version='3.4.8',
        include_rel='SDL3_image/SDL_image.h',
        src_dir='src/SdlSharp.Image',
        native_file='src/SdlSharp.Image/Native/Image.cs',
        test_dll='tests/SdlSharp.Image.Tests/bin/{config}/net10.0/SdlSharp.Image.Tests.dll',
        manifest='audit/sdl3-image-coverage-3.4.8.json',
    ),
    dict(
        name='SDL3_ttf',
        prefix='TTF_',
        version_prefix='SDL_TTF_',
        expected_version='3.2.2',
        include_rel='SDL3_ttf/SDL_ttf.h',
        src_dir='src/SdlSharp.Ttf',
        native_file='src/SdlSharp.Ttf/Native/Ttf.cs',
        test_dll='tests/SdlSharp.Ttf.Tests/bin/{config}/net10.0/SdlSharp.Ttf.Tests.dll',
        manifest='audit/sdl3-ttf-coverage-3.2.2.json',
    ),
    dict(
        name='SDL3_mixer',
        prefix='MIX_',
        version_prefix='SDL_MIXER_',
        expected_version='3.2.4',
        include_rel='SDL3_mixer/SDL_mixer.h',
        src_dir='src/SdlSharp.Mixer',
        native_file='src/SdlSharp.Mixer/Native/Mixer.cs',
        test_dll='tests/SdlSharp.Mixer.Tests/bin/{config}/net10.0/SdlSharp.Mixer.Tests.dll',
        manifest='audit/sdl3-mixer-coverage-3.2.4.json',
    ),
]

PRIMITIVES = {
    'void': 'Void', 'bool': 'Byte', 'Boolean': 'Byte', 'char': 'Byte',
    'int': 'Int32', 'unsigned int': 'UInt32', 'float': 'Single', 'double': 'Double',
    'Uint8': 'Byte', 'Sint8': 'SByte', 'Uint16': 'UInt16', 'Sint16': 'Int16',
    'Uint32': 'UInt32', 'Sint32': 'Int32', 'Uint64': 'UInt64', 'Sint64': 'Int64',
    'size_t': 'UIntPtr', 'TTF_FontStyleFlags': 'UInt32', 'TTF_SubStringFlags': 'UInt32',
}


def strip_comments(text):
    return re.sub(r'//[^\n]*|/\*.*?\*/', '', text, flags=re.S)


def parameter_types(parameters):
    return [re.sub(r'\b\w+\s*$', '', p.strip()).strip() for p in parameters.split(',')
            if p.strip() not in ('void', '', '...')]


def normalize(value, callbacks):
    value = re.sub(r'\b(const|restrict)\b', '', value).strip()
    value = re.sub(r'\s*\*\s*', '*', value)
    value = ' '.join(value.split())
    if value.startswith('callback('):
        parameters, result = value[9:].split(')->', 1)
        return 'callback(' + ','.join(normalize(p, callbacks) for p in parameters.split(',') if p) + ')->' + normalize(result, callbacks)
    base = value.rstrip('*')
    pointers = value[len(base):]
    if base in callbacks:
        result, parameters = callbacks[base]
        return 'callback(' + ','.join(normalize(p, callbacks) for p in parameter_types(parameters)) + ')->' + normalize(result, callbacks) + pointers
    if base in PRIMITIVES:
        return PRIMITIVES[base] + pointers
    return value


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--headers', type=pathlib.Path, required=True,
                        help='Include root containing SDL3/, SDL3_image/, SDL3_ttf/, SDL3_mixer/')
    parser.add_argument('--cc', default='cc')
    parser.add_argument('--configuration', default='Release')
    parser.add_argument('--roll-forward', default=None, help='Optional dotnet --roll-forward mode')
    parser.add_argument('--write', action='store_true', help='Write/update audit coverage manifests')
    args = parser.parse_args()

    headers = args.headers.resolve()

    for sat in SATELLITES:
        header_path = headers / sat['include_rel']
        raw = header_path.read_text()
        clean = strip_comments(raw)

        # Verify pinned header version
        ver = '.'.join(
            re.search(r'#define\s+' + sat['version_prefix'] + n + r'_VERSION\s+(\d+)', raw)[1]
            for n in ('MAJOR', 'MINOR', 'MICRO')
        )
        assert ver == sat['expected_version'], f"{sat['name']}: expected {sat['expected_version']}, got {ver}"

        # Parse declarations & callbacks
        declarations = re.findall(
            r'extern\s+SDL_DECLSPEC\s+([^;{}]+?)\s*SDLCALL\s+(' + sat['prefix'] + r'\w+)\s*\(([^;]*?)\)\s*;',
            clean, re.S)
        callbacks = {
            name: (rt.strip(), params)
            for rt, name, params in re.findall(
                r'typedef\s+([^;{}]+?)\s*\(SDLCALL\s*\*(' + sat['prefix'] + r'\w+)\)\s*\(([^;]*?)\)\s*;',
                clean, re.S)
        }
        prototypes = {name: (rt.strip(), params) for rt, name, params in declarations}

        # Coverage check
        native_text = strip_comments((ROOT / sat['native_file']).read_text())
        imports = set(re.findall(r'EntryPoint\s*=\s*"(' + sat['prefix'] + r'\w+)"', native_text))
        src_root = ROOT / sat['src_dir']
        managed = {
            f.relative_to(ROOT).as_posix(): strip_comments(f.read_text())
            for f in sorted(src_root.rglob('*.cs'), key=lambda p: p.parts)
            if 'Native' not in f.parts and 'obj' not in f.parts and 'bin' not in f.parts
        }

        rows = []
        for rt, sym, params in declarations:
            refs = [path for path, text in managed.items() if re.search(r'\b' + sym + r'\s*\(', text)]
            row = {
                'symbol': sym,
                'header': header_path.name,
                'signature': ' '.join((rt + ' (' + params + ')').split()),
            }
            if sym in imports:
                row['native'] = sat['native_file']
                row['managedReferences'] = refs
                row['status'] = 'managed-reference' if refs else 'managed-gap'
            else:
                row['status'] = 'api-gap'
            rows.append(row)

        known = {r['symbol'] for r in rows}
        assert not (imports - known), f"{sat['name']}: imports absent from header: {imports - known}"
        counts = dict(sorted(collections.Counter(r['status'] for r in rows).items()))
        assert counts.get('api-gap', 0) == 0 and counts.get('managed-gap', 0) == 0, f"{sat['name']}: coverage gaps: {counts}"

        manifest_data = {
            'library': sat['name'],
            'version': ver,
            'redistVersion': '1.0.2',
            'counts': counts,
            'headerSha256': hashlib.sha256(clean.encode()).hexdigest(),
            'functions': rows,
        }
        manifest_path = ROOT / sat['manifest']
        encoded = json.dumps(manifest_data, indent=2) + '\n'
        if args.write:
            manifest_path.write_text(encoded)
        else:
            assert manifest_path.read_text() == encoded, f"{sat['name']}: coverage baseline stale; run with --write"

        # ABI & signature check via test executable --abi
        with tempfile.TemporaryDirectory(prefix=f"abi-{sat['name']}-") as tmp_str:
            tmp = pathlib.Path(tmp_str)
            managed_json = tmp / 'managed.json'
            dll = ROOT / sat['test_dll'].format(config=args.configuration)
            cmd = ['dotnet']
            if args.roll_forward:
                cmd += ['--roll-forward', args.roll_forward]
            cmd += [str(dll), '--abi', str(managed_json)]
            subprocess.run(cmd, check=True)
            data = json.loads(managed_json.read_text())

            mismatches = []
            for fn in data['functions']:
                name = fn['name']
                if name not in prototypes:
                    mismatches.append(f'{name}: not in header')
                    continue
                rt, params = prototypes[name]
                expected = [normalize(rt, callbacks)] + [normalize(p, callbacks) for p in parameter_types(params)]
                actual = [normalize(fn['result'], callbacks)] + [normalize(p, callbacks) for p in fn['parameters']]
                if expected != actual:
                    mismatches.append(f'{name}: native={expected}, managed={actual}')
            if mismatches:
                raise ValueError(f"{sat['name']} signature mismatches:\n" + '\n'.join(mismatches))

            c = [
                f'#include <{sat["include_rel"]}>',
                '#include <stdio.h>',
                '#include <stddef.h>',
                '#include <string.h>',
                'int main(void) { int failures = 0;',
            ]
            checks = 0

            def emit_check(expr, expected, label):
                nonlocal checks
                checks += 1
                c.append(
                    f'if ((unsigned long long)({expr}) != {int(expected) % 2**64}ULL) '
                    f'{{ printf("{label}: expected {expected}, native %llu\\n", (unsigned long long)({expr})); failures++; }}'
                )

            for name, size in data['sizes'].items():
                emit_check(f'sizeof({name})', size, 'sizeof ' + name)
            for name, offset in data['offsets'].items():
                typename, field = name.split('.')
                emit_check(f'offsetof({typename}, {field})', offset, 'offsetof ' + name)
            for name, value in data['constants'].items():
                if re.fullmatch(r'-?\d+', value):
                    emit_check(name, value, name)
                else:
                    checks += 1
                    c.append(
                        f'if (strcmp({name}, {json.dumps(value)}) != 0) '
                        f'{{ printf("String mismatch {name}: expected %s, native %s\\n", {json.dumps(value)}, {name}); failures++; }}'
                    )
            c.append(f'printf("{sat["name"]} {ver}: {len(rows)} functions covered; {len(data["functions"])} signatures + {checks} ABI checks, %d mismatches.\\n", failures); return failures != 0; }}')
            probe_c = tmp / 'probe.c'
            probe_bin = tmp / 'probe'
            probe_c.write_text('\n'.join(c))
            subprocess.run([args.cc, '-I', str(headers), str(probe_c), '-o', str(probe_bin)], check=True)
            subprocess.run([str(probe_bin)], check=True)


if __name__ == '__main__':
    main()
