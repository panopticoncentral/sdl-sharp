#!/usr/bin/env python3
"""Check every SDL binary in SdlSharp.Redist 1.0.2 (SDL3, SDL3_image, SDL3_ttf, SDL3_mixer)
for bound exports and pinned binary hashes across all five RIDs.

On macOS, nm reads both Mach-O architectures; PE export tables are parsed directly.
This does not execute foreign-platform binaries or claim cross-platform runtime tests.
"""
import argparse
import hashlib
import json
import pathlib
import re
import struct
import subprocess

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--redist', type=pathlib.Path)
parser.add_argument('--write', action='store_true', help='Record reviewed package hashes')
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parents[1]


def pe_exports(data):
    pe = struct.unpack_from('<I', data, 0x3c)[0]
    assert data[pe:pe + 4] == b'PE\0\0'
    sections = struct.unpack_from('<H', data, pe + 6)[0]
    optional_size = struct.unpack_from('<H', data, pe + 20)[0]
    optional = pe + 24
    is64 = struct.unpack_from('<H', data, optional)[0] == 0x20b
    table = optional + optional_size

    def offset(rva):
        for index in range(sections):
            size, address, raw_size, raw = struct.unpack_from('<IIII', data, table + index * 40 + 8)
            if address <= rva < address + max(size, raw_size):
                return raw + rva - address
        raise ValueError(f'No section for RVA {rva}')

    export_rva = struct.unpack_from('<I', data, optional + (112 if is64 else 96))[0]
    directory = offset(export_rva)
    count = struct.unpack_from('<I', data, directory + 24)[0]
    names = offset(struct.unpack_from('<I', data, directory + 32)[0])
    result = set()
    for index in range(count):
        name = offset(struct.unpack_from('<I', data, names + index * 4)[0])
        result.add(data[name:data.index(b'\0', name)].decode('ascii'))
    return result


def read_exports(binary, data):
    if binary.suffix == '.dll':
        return pe_exports(data)
    return {line.split()[-1].removeprefix('_') for line in
            subprocess.check_output(['nm', '-gU', str(binary)], text=True).splitlines() if line.split()}


core_manifest = json.loads((root / 'audit/sdl3-coverage-3.4.18.json').read_text())
if args.redist is None:
    assets = json.loads((root / 'src/SdlSharp/obj/project.assets.json').read_text())
    package = assets['libraries']['SdlSharp.Redist/' + core_manifest['redistVersion']]['path']
    args.redist = next(pathlib.Path(folder) / package for folder in assets['packageFolders']
                       if (pathlib.Path(folder) / package).is_dir())

libraries = [
    dict(name='SDL3', dll='SDL3.dll', dylib='libSDL3.dylib',
         manifest=core_manifest, check_revision='SDL-release-3.4.18-0-g829a65d76 (libsdl.org)'),
    dict(name='SDL3_image', dll='SDL3_image.dll', dylib='libSDL3_image.dylib',
         manifest=json.loads((root / 'audit/sdl3-image-coverage-3.4.8.json').read_text()), check_revision=None),
    dict(name='SDL3_ttf', dll='SDL3_ttf.dll', dylib='libSDL3_ttf.dylib',
         manifest=json.loads((root / 'audit/sdl3-ttf-coverage-3.2.2.json').read_text()), check_revision=None),
    dict(name='SDL3_mixer', dll='SDL3_mixer.dll', dylib='libSDL3_mixer.dylib',
         manifest=json.loads((root / 'audit/sdl3-mixer-coverage-3.2.4.json').read_text()), check_revision=None),
]

records = []
for lib in libraries:
    functions = {row['symbol'] for row in lib['manifest']['functions'] if 'native' in row}
    for rid in ['osx-arm64', 'osx-x64', 'win-arm64', 'win-x64', 'win-x86']:
        binary = args.redist / 'runtimes' / rid / 'native' / (lib['dll'] if rid.startswith('win-') else lib['dylib'])
        data = binary.read_bytes()
        entry = dict(library=lib['name'], runtime=rid, sha256=hashlib.sha256(data).hexdigest(),
                     checkedExports=len(functions))
        if lib['check_revision'] is not None:
            revisions = sorted(set(s.decode('ascii') for s in re.findall(rb'SDL-release-[\x20-\x7e]+', data)))
            assert revisions == [lib['check_revision']], (rid, revisions)
            entry['revision'] = revisions[0]
        exports = read_exports(binary, data)
        missing = sorted(functions - exports)
        if missing:
            raise ValueError(f"{lib['name']} {rid}: missing {missing}")
        records.append(entry)
    print(f"{lib['name']}: {len(functions)} bound exports verified across all 5 RIDs.")

baseline = dict(package='SdlSharp.Redist', packageVersion=core_manifest['redistVersion'], binaries=records)
encoded = json.dumps(baseline, indent=2) + '\n'
path = root / 'audit/sdl3-native-binaries-3.4.18.json'
if args.write:
    path.write_text(encoded)
elif path.read_text() != encoded:
    raise SystemExit('Packaged native binaries differ from the reviewed baseline.')
