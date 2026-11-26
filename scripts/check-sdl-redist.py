#!/usr/bin/env python3
"""Check every SDL binary in SdlSharp.Redist 1.0.1 for the bound exports and revision.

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


manifest = json.loads((root / 'audit/sdl3-coverage-3.4.18.json').read_text())
functions = {row['symbol'] for row in manifest['functions'] if 'native' in row}
if args.redist is None:
    assets = json.loads((root / 'src/SdlSharp/obj/project.assets.json').read_text())
    package = assets['libraries']['SdlSharp.Redist/' + manifest['redistVersion']]['path']
    args.redist = next(pathlib.Path(folder) / package for folder in assets['packageFolders']
                       if (pathlib.Path(folder) / package).is_dir())
records = []
for rid in ['osx-arm64', 'osx-x64', 'win-arm64', 'win-x64', 'win-x86']:
    binary = args.redist / 'runtimes' / rid / 'native' / ('SDL3.dll' if rid.startswith('win-') else 'libSDL3.dylib')
    data = binary.read_bytes()
    revisions = sorted(set(s.decode('ascii') for s in re.findall(rb'SDL-release-[\x20-\x7e]+', data)))
    assert revisions == ['SDL-release-3.4.18-0-g829a65d76 (libsdl.org)'], (rid, revisions)
    if binary.suffix == '.dll':
        exports = pe_exports(data)
    else:
        exports = {line.split()[-1].removeprefix('_') for line in
                   subprocess.check_output(['nm', '-gU', str(binary)], text=True).splitlines() if line.split()}
    missing = sorted(functions - exports)
    if missing:
        raise ValueError(f'{rid}: missing {missing}')
    records.append(dict(runtime=rid, sha256=hashlib.sha256(data).hexdigest(),
                        revision=revisions[0], checkedExports=len(functions)))
    print(f'{rid}: {len(functions)} bound exports present; revision matches SDL 3.4.18.')
baseline = dict(package='SdlSharp.Redist', packageVersion=manifest['redistVersion'], binaries=records)
encoded = json.dumps(baseline, indent=2) + '\n'
path = root / 'audit/sdl3-native-binaries-3.4.18.json'
if args.write:
    path.write_text(encoded)
elif path.read_text() != encoded:
    raise SystemExit('Packaged native binaries differ from the reviewed baseline.')
