# Contributing to Proposition

Authors and reviewers follow the [RiseOn rules](https://github.com/riseongamestudio/upm/blob/f1e29294282e631523e2fdf76ae2eb377dcba9ce/CONTRIBUTING.md). Python 3.11+ is required. Tooling is pinned to `f1e29294282e631523e2fdf76ae2eb377dcba9ce`; the launcher verifies its digest. Review tooling changes before updating each caller through the official updater. Verify public availability before release.

```text
python tools/riseon.py bootstrap
python tools/riseon.py check --all --worktree --repository riseongamestudio/Proposition
python tools/riseon.py check --all --ref HEAD --repository riseongamestudio/Proposition
```

Record behavior, breaking API/data changes and the intended semantic version in the Unreleased changelog. Preserve published facts, asset GUIDs, C# byte conventions and Odin assembly boundaries. Do not add compatibility aliases. Lint does not replace real Inspector, callback, Undo or native acceptance.

Use disposable Unity 6000.7.0f1 or newer projects with the exact Core and Serialization dependency closure. Retain one required no-Odin/Odin Editor/Android/iOS result per applicable failure class, logs, XML and process receipts; explicitly list missing acceptance. Count changes require zero/positive boundary checks for both connective types. UI changes require narrow (300-360 px) and wide (about 700 px) rendered and interaction checks. Native changes require their declared build/device checks. Use the official hidden Unity launcher; never test in a game project or modify account settings.

## Policy fixtures

The policy helper copies fixtures into disposable Runtime/Editor assemblies. Supply current packages explicitly:

```text
python tools/test_proposition_policy.py --workdir D:/Temp/PropositionPolicyProbe --odin <Sirenix> --unity <Unity.exe> --core <Core-package> --serialization <Serialization-package> --tooling <verified-UPM-root> --player
```

The helper runs policy/provider, nested graph, evaluation/count and compilation probes. The optional `--picker` probe needs a separately authorized guarded graphics host and is not included by default. The retired engine-internal transient-window shim is removed. The older picker probe still uses private Odin/Core test bindings; treat it as unverified on current dependencies until that focused GUI acceptance is authorized. Callback assertions do not prove native pixels, hit bounds or keyboard Undo.

Retain results.txt, picker-results.txt when selected, player-results.txt, logs and JSON command receipts. Tests add the Core.Editor reference only to the disposable copy; release payloads must not gain fixture references. Follow the pinned release workflow: review exact source, dependency closure, dry-run archive and required acceptance before authorized remote publication. PR/push lint is read-only and receives no secrets. Infrastructure is export-ignored.
