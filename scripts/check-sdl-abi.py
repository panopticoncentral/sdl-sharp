#!/usr/bin/env python3
"""Compare managed layouts/constants with the pinned SDL headers using a C compiler.

Usage: python3 scripts/check-sdl-abi.py --headers ../SDL/include
Requires Python 3, clang (or --cc), and the .NET 10 SDK. No third-party packages.
"""
import argparse
import json
import pathlib
import re
import subprocess
import tempfile

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--headers', type=pathlib.Path, required=True)
parser.add_argument('--cc', default='clang')
parser.add_argument('--configuration', default='Release')
args = parser.parse_args()
root = pathlib.Path(__file__).resolve().parents[1]
headers = args.headers.resolve()
source = '\n'.join(p.read_text() for p in (headers / 'SDL3').glob('*.h'))
symbols = set(re.findall(r'\bSDL_\w+\b', source))
clean = re.sub(r'/\*.*?\*/', '', source, flags=re.S)
prototype = re.compile(r'extern SDL_DECLSPEC\s+([^;{}]+?)\s*SDLCALL\s+(SDL_\w+)\s*\((.*?)\)\s*[^;]*;', re.S)
prototypes = {name: (result.strip(), parameters) for result, name, parameters in prototype.findall(clean)}
callbacks = {name: (result.strip(), parameters) for result, name, parameters in
             re.findall(r'typedef\s+([^;{}]+?)\s*\(SDLCALL\s*\*(SDL_\w+)\)\s*\((.*?)\)\s*;', clean, re.S)}
type_aliases = dict((name, value) for value, name in re.findall(r'typedef\s+(\w+)\s+(SDL_\w+)\s*;', clean))
primitives = {'void': 'Void', 'bool': 'Byte', 'Boolean': 'Byte', 'char': 'Byte', 'int': 'Int32',
              'unsigned short': 'UInt16', 'unsigned char': 'Byte', 'unsigned int': 'UInt32', 'float': 'Single', 'double': 'Double', 'Uint8': 'Byte', 'Sint8': 'SByte',
              'Uint16': 'UInt16', 'Sint16': 'Int16', 'Uint32': 'UInt32', 'Sint32': 'Int32',
              'Uint64': 'UInt64', 'Sint64': 'Int64', 'size_t': 'UIntPtr',
              'SDL_MetalView': 'IntPtr', 'VkInstance': 'IntPtr', 'VkPhysicalDevice': 'IntPtr',
              'VkSurfaceKHR': 'UInt64', 'SDL_CameraPermissionState': 'Int32', 'SDL_GLContext': 'SDL_GLContextState*'}


def parameter_types(parameters):
    return [re.sub(r'\b\w+\s*$', '', p.strip()).strip() for p in parameters.split(',')
            if p.strip() not in ('void', '', '...')]


def normalize(value):
    value = re.sub(r'\b(const|restrict|SDL_PRINTF_FORMAT_STRING)\b', '', value).strip()
    value = re.sub(r'\s*\*\s*', '*', value)
    value = ' '.join(value.split())
    if value == 'wchar_t*':
        # HID text uses platform-width buffers; their encodings are tested separately.
        return 'Void*'
    if value == 'struct VkAllocationCallbacks*':
        return 'IntPtr'
    if value.startswith('callback('):
        parameters, result = value[9:].split(')->', 1)
        return 'callback(' + ','.join(normalize(p) for p in parameters.split(',') if p) + ')->' + normalize(result)
    base = value.rstrip('*')
    pointers = value[len(base):]
    if base in callbacks:
        result, parameters = callbacks[base]
        return 'callback(' + ','.join(normalize(p) for p in parameter_types(parameters)) + ')->' + normalize(result) + pointers
    if base in primitives:
        return primitives[base] + pointers
    if base in type_aliases:
        return normalize(type_aliases[base]) + pointers
    return value
aliases = {'SDL_Event.editCandidates': 'edit_candidates', 'SDL_GUID.data0': 'data[0]',
           'SDL_GUID.data1': 'data[8]', 'SDL_PixelFormatDetails.padding0': 'padding[0]',
           'SDL_PixelFormatDetails.padding1': 'padding[1]'}
for i, field in enumerate(['background', 'text', 'button_border', 'button_background', 'button_selected']):
    aliases['SDL_MessageBoxColorScheme.' + field] = f'colors[{i}]'

with tempfile.TemporaryDirectory(prefix='sdl-abi-') as tmp:
    tmp = pathlib.Path(tmp)
    managed = tmp / 'managed.json'
    runner = root / 'tests/SdlSharp.Tests/bin' / args.configuration / 'net10.0/SdlSharp.Tests.dll'
    subprocess.run(['dotnet', str(runner), '--abi', str(managed)], check=True)
    data = json.loads(managed.read_text())
    mismatches = []
    for function in data['functions']:
        name = function['name']
        if name not in prototypes:
            raise ValueError(f'Binding has no SDL 3.4.18 declaration: {name}')
        result, parameters = prototypes[name]
        native = [normalize(result)] + [normalize(p) for p in parameter_types(parameters)]
        actual = [normalize(function['result'])] + [normalize(p) for p in function['parameters']]
        # SDL_FunctionPointer is intentionally exposed as an address by Gl.GetProcAddress.
        if name in ('SDL_GL_GetProcAddress', 'SDL_Vulkan_GetVkGetInstanceProcAddr') and native[0] == 'SDL_FunctionPointer':
            native[0] = 'IntPtr'
        if name in ('SDL_Metal_GetLayer', 'SDL_GetRenderMetalLayer', 'SDL_GetRenderMetalCommandEncoder') and native[0] == 'Void*':
            native[0] = 'IntPtr'
        # SDL_SetError's private import supplies zero varargs after escaping all percent signs.
        if native != actual:
            mismatches.append(f'{name}: native={native}, managed={actual}')
    if mismatches:
        raise ValueError('Signature mismatches:\n' + '\n'.join(mismatches))
    print(f"Checked {len(data['functions'])} P/Invoke signatures (including callback shapes).", flush=True)
    c = ['#include <SDL3/SDL.h>', '#include <stdio.h>', '#include <stddef.h>', '#include <string.h>',
         '#if SDL_VERSION != 3004018', '#error Expected SDL 3.4.18 headers', '#endif',
         'int main(void) { int failures = 0;']
    checks = 0

    def check(expression, expected, label):
        global checks
        checks += 1
        c.append(f'if ((unsigned long long)({expression}) != {int(expected) % 2**64}ULL) '
                 f'{{ printf("{label}: expected {expected}, native %llu\\n", '
                 f'(unsigned long long)({expression})); failures++; }}')

    for name, size in data['sizes'].items():
        if name not in symbols:
            raise ValueError(f'Unknown native type: {name}')
        check(f'sizeof({name})', size, 'sizeof ' + name)
    for name, offset in data['offsets'].items():
        typename, field = name.split('.')
        check(f'offsetof({typename}, {aliases.get(name, field)})', offset, 'offsetof ' + name)
    for name, value in data['constants'].items():
        if name not in symbols:
            raise ValueError(f'Unknown native constant: {name}')
        if re.fullmatch(r'-?\d+', value):
            check(name, value, name)
        elif re.fullmatch(r'-?\d+\.\d+', value):
            checks += 1
            c.append(f'if ({name} != (float){value}) {{ puts("Float mismatch: {name}"); failures++; }}')
        else:
            checks += 1
            c.append(f'if (strcmp({name}, {json.dumps(value)}) != 0) '
                     f'{{ puts("String mismatch: {name}"); failures++; }}')
    c.append(f'printf("Checked {checks} sizes, offsets, and constants; %d mismatches.\\n", failures); return failures != 0; }}')
    probe = tmp / 'probe.c'
    probe.write_text('\n'.join(c))
    subprocess.run([args.cc, '-I', str(headers), str(probe), '-o', str(tmp / 'probe')], check=True)
    subprocess.run([str(tmp / 'probe')], check=True)
