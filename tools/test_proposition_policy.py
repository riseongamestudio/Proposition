"""Run Proposition and Serialization policy fixtures with Odin in a temporary project."""
from pathlib import Path
import sys
import argparse
import json
import shutil
import subprocess
import time


def local_dependencies(roots):
    manifests = {}
    for name, root in roots.items():
        package = json.loads((Path(root) / 'package.json').read_text(encoding='utf-8-sig'))
        if package.get('name') != name or not package.get('version'):
            raise ValueError('Local package identity/version differs: ' + name)
        if package.get('unity') != '6000.7' or package.get('unityRelease') != '0f1':
            raise ValueError('Expected current-wave Unity 6000.7.0f1 manifest: ' + name)
        manifests[name] = package
    for package in manifests.values():
        for name, version in package.get('dependencies', {}).items():
            if name in manifests and manifests[name]['version'] != version:
                raise ValueError('Local prerequisite version differs: ' + name)
    return {name: 'file:' + Path(root).resolve().as_posix() for name, root in roots.items()}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--workdir', required=True, type=Path)
    parser.add_argument('--odin', required=True, type=Path, help='Existing Sirenix folder to copy')
    parser.add_argument('--unity', required=True, type=Path)
    parser.add_argument('--core', required=True, type=Path, help='Local Core package')
    parser.add_argument('--serialization', required=True, type=Path)
    parser.add_argument('--player', action='store_true')
    parser.add_argument('--picker', action='store_true', help='Opt-in unverified picker probe; requires authorized guarded graphics host')
    parser.add_argument('--tooling', type=Path, required=True, help='Verified pinned UPM checkout or bundle')
    args = parser.parse_args()
    sys.path.insert(0, str(args.tooling.resolve() / 'tools'))
    from riseon.unity_process import run_unity
    output = args.workdir.resolve()
    if not output.is_relative_to(Path('D:/Temp').resolve()):
        parser.error('--workdir must be under D:/Temp')
    repo = Path(__file__).resolve().parents[1]
    dependencies = local_dependencies({'com.riseon.proposition': repo, 'com.riseon.core': args.core, 'com.riseon.serialization': args.serialization})
    if output.exists():
        parser.error('--workdir must be fresh')
    snapshot = output / 'Candidate'
    project = output / 'UnityTest'
    shutil.copytree(repo, snapshot, ignore=shutil.ignore_patterns('.git', 'tools', '.riseon-cache', '.riseon-state'), dirs_exist_ok=True)
    for filename, folder in [('PolicyTarget.cs', 'Runtime'), ('PropositionPolicyProbe.cs', 'Editor')]:
        shutil.copy2(repo / 'tools/fixtures~' / filename, snapshot / folder / filename)
    # The fixture runs inside the copied Editor assembly to inspect internal tree state.
    asmdef = snapshot / 'Editor/RiseOn.Proposition.Editor.asmdef'
    assembly = json.loads(asmdef.read_bytes())
    assembly['references'].append('RiseOn.Core.Editor')
    asmdef.write_bytes(json.dumps(assembly, indent=4).encode())
    assets = project / 'Assets'
    (assets / 'Editor').mkdir(parents=True, exist_ok=True)
    settings = project / 'ProjectSettings'
    packages = project / 'Packages'
    for folder in (assets, settings, packages):
        folder.mkdir(parents=True, exist_ok=True)
    shutil.copytree(args.odin, assets / 'Plugins/Sirenix', dirs_exist_ok=True)
    shutil.copy2(repo / 'tools/fixtures~/PolicyConsumer.cs', assets / 'PolicyConsumer.cs')
    if not (settings / 'ProjectSettings.asset').exists():
        (settings / 'ProjectSettings.asset').write_bytes(b"%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!129 &1\nPlayerSettings:\n  m_ObjectHideFlags: 0\n  serializedVersion: 28\n  companyName: RiseOn\n  productName: Proposition Policy Probe\n  scriptingDefineSymbols:\n    Android: ODIN_INSPECTOR_4_1_4_1\n    Standalone: ODIN_INSPECTOR_4_1_4_1\n    iPhone: ODIN_INSPECTOR_4_1_4_1\n")
    (settings / 'ProjectVersion.txt').write_bytes(b'm_EditorVersion: 6000.7.0f1\n')
    manifest = {'dependencies': {
        **dependencies,
        'com.riseon.proposition': 'file:' + snapshot.as_posix(),
        'com.unity.modules.imgui': '1.0.0',
        'com.unity.modules.uielements': '1.0.0',
        'com.unity.nuget.newtonsoft-json': '3.2.1',
        'com.unity.mathematics': '1.3.2',
    }}
    (packages / 'manifest.json').write_bytes(json.dumps(manifest, indent=2).encode())
    methods = ['Run'] + (['RunPicker'] if args.picker else []) + (['CompilePlayers'] if args.player else [])
    for method in methods:
        command = [str(args.unity), '-batchmode', *([] if method == 'RunPicker' else ['-nographics']), '-quit', '-projectPath', str(project),
                   '-logFile', str(output / (method + '.log')), '-executeMethod',
                   'RiseOn.Proposition.Editor.PropositionPolicyProbe.' + method]
        started = time.monotonic()
        try:
            flags = command[1:]
            index = flags.index('-logFile'); log = Path(flags[index + 1]); del flags[index:index + 2]
            code = run_unity(args.unity, flags, log, 300, cwd=project)
            receipt = {'command': command, 'exit': code, 'seconds': round(time.monotonic() - started, 2)}
        except subprocess.TimeoutExpired:
            receipt = {'command': command, 'timeout': 300}
        (output / (method + '-command.json')).write_bytes(json.dumps(receipt, indent=2).encode())
        print(json.dumps(receipt), flush=True)
        if receipt.get('exit', 1) != 0:
            return receipt.get('exit', 1)
    return 0


if __name__ == '__main__':
    raise SystemExit(main())
