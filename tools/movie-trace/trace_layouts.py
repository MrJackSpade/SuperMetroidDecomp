"""Writes godot/game/tests/movies/TraceLayouts.Generated.cs: the layouts the committed movie traces are kept in.

A layout is the runs of the cartridge's memory a trace keeps for every record, in ascending order of address. They are
listed in tools/replay-trace-compactor/layouts.json, which the compactor packs the traces by; this checks each against
the size every trace kept in it gives in its manifest, so the Godot movie tests read the traces by the same layouts.

Run from anywhere: python tools/movie-trace/trace_layouts.py
"""
import json
import os
import sys

ROOT = os.path.normpath(os.path.join(os.path.dirname(__file__), '..', '..'))
LAYOUTS = os.path.join(ROOT, 'tools', 'replay-trace-compactor', 'layouts.json')
TRACES = os.path.join(ROOT, 'csharp', 'test-fixtures', 'replay-traces')
OUT = os.path.join(ROOT, 'godot', 'game', 'tests', 'movies', 'TraceLayouts.Generated.cs')


def property_name(name: str) -> str:
    return ''.join(part.capitalize() for part in name.split('-'))


def manifests() -> list[tuple[str, dict]]:
    found = []
    for trace in sorted(os.listdir(TRACES)):
        path = os.path.join(TRACES, trace, 'compact-manifest.json')
        if os.path.exists(path):
            found.append((trace, json.load(open(path, encoding='utf-8'))))
    return found


def main() -> int:
    layouts = json.load(open(LAYOUTS, encoding='utf-8'))['layouts']
    traces = manifests()
    lines = [
        '// Written by tools/movie-trace/trace_layouts.py from tools/replay-trace-compactor/layouts.json.',
        '// Do not edit: run the tool again.',
        'namespace Game.Tests.Movies;',
        '',
        '/// <summary>The layouts the committed movie traces are kept in: the runs of the cartridge\'s memory each record holds, in ascending order of address.</summary>',
        'public static class TraceLayouts',
        '{',
        '    /// <summary>The runs of the layout named <paramref name="layout"/>: where each starts and how long it is.</summary>',
        '    public static (int Start, int Length)[] Of(string layout) => layout switch',
        '    {',
    ]
    bodies = []
    for entry in layouts:
        name, field = entry['name'], property_name(entry['name'])
        ranges = sorted((start, length) for start, length in entry['ranges'])
        for (start, length), (following, _) in zip(ranges, ranges[1:]):
            if start + length > following:
                raise SystemExit(f'the layout {name} keeps ${start:04X}+{length} and ${following:04X}, which overlap')
        total = sum(length for _, length in ranges)
        kept = [(trace, manifest) for trace, manifest in traces if manifest['layout'] == name]
        if not kept:
            raise SystemExit(f'no committed trace is kept in the layout {name}')
        for trace, manifest in kept:
            if manifest['payloadBytes'] != total:
                raise SystemExit(f'{name} comes to {total} bytes; the trace {trace} is kept in it at {manifest["payloadBytes"]}')
        lines.append(f'        "{name}" => {field},')
        bodies.append(f'    /// <summary>The layout "{name}": {len(ranges)} runs, {total} bytes a record.</summary>')
        bodies.append(f'    private static readonly (int Start, int Length)[] {field} =')
        bodies.append('    [')
        for at in range(0, len(ranges), 6):
            bodies.append('        ' + ' '.join(f'(0x{start:04X}, {length}),' for start, length in ranges[at:at + 6]))
        bodies.append('    ];')
        bodies.append('')
        print(f'{name}: {len(ranges)} runs, {total} bytes a record')
    lines.append('        _ => throw new System.IO.InvalidDataException($"No movie trace layout is named \\"{layout}\\"."),')
    lines.append('    };')
    lines.append('')
    lines.extend(bodies[:-1])
    lines.append('}')
    with open(OUT, 'w', encoding='utf-8', newline='\n') as out:
        out.write('\n'.join(lines) + '\n')
    return 0


if __name__ == '__main__':
    sys.exit(main())
