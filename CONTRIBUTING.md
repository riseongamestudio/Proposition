# Contributing to Proposition

Authors and reviewers follow the [RiseOn revision 1 rules](https://github.com/riseongamestudio/upm/blob/6d334afd277a72a5e6a8afefeaa502de2e718e6f/CONTRIBUTING.md). The launcher, lint and release callers are pinned to `6d334afd277a72a5e6a8afefeaa502de2e718e6f`. Update the SHA and digest only after reviewing the tooling diff.

Use Python 3.11+. Run `python tools/riseon.py bootstrap`, then install the requirements at the returned path. The launcher verifies the SHA and digest before execution. Supply an existing exact-revision UPM clone with `--tooling-root <clone-upm>`. Verify bootstrap from a fresh copy without caches and verify the public pin before accepting CI.

```text
python tools/riseon.py check --all --worktree --repository riseongamestudio/Proposition
python tools/riseon.py check --all --ref HEAD --repository riseongamestudio/Proposition
```

Record behavior and migration instructions under `[Unreleased]`. Check links, dependencies, C# UTF-8 BOM/CRLF/no final newline, and preserve existing GUIDs. Review no-Odin and Odin Editor/Android/iOS logs from a [fresh sandbox](https://github.com/riseongamestudio/upm/blob/6d334afd277a72a5e6a8afefeaa502de2e718e6f/docs/sandbox.md). UI/native changes require relevant captures, interaction evidence or builds/device checks. Lint does not replace these checks.

Follow the [release process](https://github.com/riseongamestudio/upm/blob/6d334afd277a72a5e6a8afefeaa502de2e718e6f/docs/standards/release.md): commit source first, verify dependency closure, and inspect a dry-run before authorized remote operations. Lint workflows are read-only and receive no secrets. Export-ignore keeps launchers, workflows and tooling configuration outside the package archive.

## Proposition tree policy fixtures

Run the fixture with real Odin in a private copy under `D:/Temp`. The runner must not change source packages or game data. Supply the existing Sirenix directory, local Core and Serialization packages. The current package requires Serialization 4.0.0; the policy API originated in Serializables 2.1.0.

```text
python tools/test_proposition_policy.py --workdir D:/Temp/PropositionPolicyProbe --odin <Sirenix> --unity <Unity.exe> --utils <Core> --serializables <Serialization> --tooling <verified-upm> --player
```

Read `results.txt`, `picker-results.txt`, `player-results.txt`, logs and JSON receipts from that work directory. Fixtures cover PropertyTree/provider behavior, a real ChoiceSearchWindow and callbacks, Undo/Redo/save-reload, External/cyclic graphs and existing Evaluate/count behavior. The runner copies fixtures into the private Runtime/Editor assemblies and adds only the Core.Editor probe reference; neither fixtures nor that test reference belong in the released package.

UI acceptance still requires actual mouse hit testing, layout/DPI and Undo interaction. Batchmode supplies a synthetic GUI context to invoke selectors and does not prove desktop interaction. Verify registry dependencies after Serialization 4.0.0 is served.
