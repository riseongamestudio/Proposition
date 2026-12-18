# Change log

Significant changes to Proposition are recorded here, following
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and
[Semantic Versioning](https://semver.org/). Historical entries retain the package,
namespace and assembly names used by those releases.

## [4.0.5] - 2026-12-19

### Fixed

- Require Odin Inspector 4.1 with the single ODIN_INSPECTOR_4_1 define.

## [4.0.4] - 2026-12-18

### Fixed

- Restore the read-only `PropositionSO.Proposition` accessor consumed by Debug
  5.0.6 and later. The serialized field, asset GUID and managed-reference
  format remain unchanged.

## [4.0.3] - 2026-12-18

### Fixed

- Restore the `PropositionSO` asset holder that is part of the documented public
  API and required by the editor tree validator. Preserve its existing asset GUID
  while using the current `RiseOn.Proposition` namespace and Serialization 5
  managed-reference format.

## [4.0.2] - 2026-12-18

- **Breaking:** Unity 6000.7.0f1 is now the minimum supported Editor version.

## [3.0.0] - 2026-12-16

### Changed

- Breaking rename: replace `com.riseon.proposition` with
  `com.riseon.proposition`. Use namespace `RiseOn.Proposition` and update assembly
  references from `RiseOn.Proposition`, `RiseOn.Proposition.Editor` and
  `RiseOn.Proposition.Requirements` to their `RiseOn.Proposition` equivalents.
  Update any affected RiseOn settings/resource paths to the singular names as
  part of the migration. No compatibility aliases are provided.
- The current dependency is `com.riseon.serialization` 4.0.0. Migrate saved
  managed-reference type identities in scenes, prefabs and assets, including
  prefab overrides, and verify save/load; see the
  [migration guide](Runtime/README.md#preserve-saved-data).

## [2.1.2] - 2026-12-09

- Require Serializables 3.0.1 or later. The release heading identifies the
  published version.

## [2.1.1] - 2026-12-07

### 2.1.1

- Require the tested minimum dependency, `com.riseon.serialization` 3.0.0.
- Keep external tooling's `.meta` files out of Git, following PackageTemplate.
  Continue tracking metadata for assets within the package.

## [2.1.0] - 2026-12-04

### Added

- Read-only `Connective`/`Operands`, `Proposition`, `Source` and `Count` accessors
  for translating trees into code. Collections have no setter. At the time of
  this entry, the additive accessor change and type filter were planned together
  for minor version 2.1.0 under Unreleased. `Evaluate()` behavior is unchanged.
- `AllowedPropositionTypes` on root fields restricts a proposition tree to
  concrete types or marker interfaces. Type pickers inherit the policy through
  `Formula` and `Not`; the choice of connective remains unrestricted.
- Inspector errors at the policy field identify disallowed existing nodes,
  including content referenced through `External` in `PropositionSO` or
  `PropositionComp`, with node and holder paths. Shared graphs and cycles are
  checked without calling `Evaluate()` or modifying data.

### Upgrade

- Install Serializables **2.1.0** or later before Propositions; it requires Utils
  **4.0.2** or later. Add the attribute only to fields that need restrictions.
  Explicitly allow `Formula`, `Not`, `True`, `False` and `External` if needed, then
  fix existing nodes reported by the Inspector. Calls to `Evaluate()`, serialized
  key names and GUIDs are unchanged.

## [2.0.2] - 2026-12-03

### Fixed

- Use the same tooling revision for the launcher, lint and release. Validate
  metadata and GUIDs at `.androidlib` plugin roots.

### Tooling alignment

- Align the launcher, checklist and lint/release workflows to one UPM revision
  with SHA and digest verification. Run `python tools/riseon.py check` as described
  in CONTRIBUTING; retain tooling in the source repository and exclude it from
  the package archive.
- Include the source repository in package metadata and use the correct manifest
  version in the README installation example. Verify C# byte identity across the
  working tree, Git blobs and archive before publishing. Keep the version
  unchanged until release.

### Fixed

- Apply Odin's `MinValue(0)` to the `count` field in At Least and At Most, preserving
  the field name, saved values, `Evaluate()` API and connective semantics.
- Focus child READMEs on integration, branch testing and shared trees instead of
  repeating the API list. Make the quick-start example self-contained with the
  required classes and namespaces.
- Add repository metadata, C# byte conventions and shared lint pinned to one
  revision for checking the working tree, Git blobs and archive.

### Changed

- Require Serializables **2.0.0** or later, which requires Utils **3.0.0** or later.
  Read both dependency changelogs to migrate removed APIs. Code using only
  Propositions needs no changes to `Evaluate()` calls or tree data. Remove direct
  uses of `[FlattenSingleKey]`; Editor tools must stop referencing the two Odin
  resolvers that became internal.

## [2.0.1] - 2026-11-20

### Changed

- Require Unity 6000.3, the development version. The `unity` field in `package.json`
  prevents Package Manager from installing the package in older Unity projects.
- Update the RiseOn dependency to the corresponding release:
  `com.riseon.serialization` 1.0.5.

## [2.0.0] - 2026-11-20

### Changed

- Store `PropositionNot.proposition` directly with `[SerializeReference]` instead
  of `SerRef<IProposition>`, matching other fields that hold a single proposition.
  Existing `Not` data is no longer readable without migration. In scenes, prefabs
  and assets, remove the `value:` layer below `proposition:`
  (`proposition:` → `value:` → `rid:` becomes `proposition:` → `rid:`), or select the
  proposition again in the Inspector.
- `PropositionComp` and `PropositionSO` are no longer abstract base classes. Each
  holds an arbitrary proposition through `[SerializeReference]`, so it can be
  shared through `External` without wrapping it in a `Formula`.

### Removed

- Replace `PropositionFormulaComp` and `PropositionFormulaSO` with
  `PropositionComp` and `PropositionSO`. Existing components and assets lose their
  script reference. Create a new holder and rebuild the tree, placing the old
  `Formula` at its root.
- Custom proposition components and assets that previously inherited from
  `PropositionComp` or `PropositionSO` must implement `IProposition` directly.

## [1.0.3] - 2026-09-25

### Fixed

- Add the package's own `RiseOn.Proposition.Requirements` assembly because it
  uses Odin directly. Missing Odin Inspector, or a missing `ODIN_INSPECTOR_4_1` define
  on the selected platform, now produces an error explaining that the package
  requires Odin.

## [1.0.2] - 2026-09-25

### Fixed

- Add `defineConstraints: ODIN_INSPECTOR_4_1` to assemblies using Odin. Without Odin,
  those assemblies are skipped and `RiseOn.Core.Requirements` provides the
  explanatory error.
- Require `com.riseon.serialization` 1.0.1 or later.

## [1.0.1] - 2026-09-25

### Fixed

- Display `Formula` directly in the Inspector for `PropositionFormulaSO` and
  `PropositionFormulaComp`, without a wrapper label.
- Hide the Script field on `PropositionFormulaComp`.

## [1.0.0] - 2026-09-23

### Added

- `IProposition` and three storage forms: `Proposition`, `PropositionComp` and
  `PropositionSO`.
- Built-in propositions: `Formula` (And, Or, AtLeast, AtMost), `Not`, `True`,
  `False` and `External`.
- `PropositionFormulaComp` and `PropositionFormulaSO` for sharing a `Formula`.


