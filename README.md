# RiseOn.Proposition

Build logical conditions as trees in the Inspector. `IProposition` exposes a single
method, `Evaluate()`. Combine propositions with `Formula`, `Not` and other built-in
nodes; write custom leaf propositions to query your game's state.

Package: `com.riseon.proposition`. Namespace: `RiseOn.Proposition`.

## Contents

- [Requirements](#requirements)
- [Installation](#installation)
- [Overview](#overview)
- [Quick start](#quick-start)
  - [Restrict the types in a tree](#restrict-the-types-in-a-tree)
- [Components](#components)
- [Change log](#change-log)
- [License](#license)

## Requirements

| Dependency | Installation | Purpose |
|---|---|---|
| Unity 6000.7.0f1 | Unity Hub | Minimum version; also used for development |
| [Odin Inspector](https://odininspector.com) | Install separately from the Asset Store | Managed-reference type pickers, `[TypeRegistryItem]` and `[Required]` |
| [`com.riseon.serialization`](https://github.com/riseongamestudio/Serialization#readme) 5.0.0 | Resolved from `package.json` | `SerRef`, `ListSerRef` and `SerObject` |

Unity Package Manager resolves declared dependencies by version using the project's
configured registries, including when this package is installed from Git. Odin is
not available through UPM; install it in the project first. If Odin is missing,
`RiseOn.Proposition.Requirements` reports an error.

## Installation

**RiseOn registry (recommended):** add the registry and dependency to
`Packages/manifest.json`. Merge these entries with the project's existing settings.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": ["com.riseon"]
    }
  ],
  "dependencies": {
    "com.riseon.proposition": "4.0.4"
  }
}
```
<!-- /riseon:self-install -->

**Git URL:** configure the RiseOn registry as above so UPM can resolve Serialization
and its Core dependency. Alternatively, install Core and then Serialization from
their Git URLs before installing Proposition. In *Package Manager → + → Add package
from git URL*, enter:

```text
https://github.com/riseongamestudio/Proposition.git
```

**Local directory:** use
`"com.riseon.proposition": "file:D:/path/to/Proposition"`. Declared dependencies
still need a registry or local installation.

For the 3.0.0 rename and saved-data migration, see the
[changelog](CHANGELOG.md#300---2026-12-16) and
[saved-data guide](Runtime/README.md#preserve-saved-data).

## Overview

A managed proposition is a `[Serializable]` class implementing `IProposition`.
Store it inline in its owner's `[SerializeReference]` field. To share a tree,
store it in a holder and use an `External` node to reference that holder:

| Holder | Use when |
|---|---|
| `PropositionComp` | Several callers in one scene share a condition |
| `PropositionSO` | A condition is shared across scenes; assets cannot reference scene objects |

Built-in nodes include `Formula`, `Not`, `True`, `False` and `External`. A `Formula`
combines its operands using `And`, `Or`, `AtLeast` or `AtMost`.

## Quick start

1. Create `HasCoins.cs` with a custom leaf proposition. This example compares
   Inspector values; a game-specific leaf can query the game's state instead.

   ```csharp
   using System;
   using RiseOn.Proposition;
   using Sirenix.OdinInspector;

   [Serializable, TypeRegistryItem("Has Coins")]
   public class HasCoins : Proposition {
       public int coins;
       public int requiredCoins = 1;

       public override bool Evaluate() {
           return coins >= requiredCoins;
       }
   }
   ```

2. Create `UnlockManager.cs` and attach it to a GameObject. In the Inspector, choose
   `Has Coins` or build a `Formula` in `unlockCondition`. Configure every required
   node before calling `CanUnlock()`.

   ```csharp
   using RiseOn.Proposition;
   using UnityEngine;

   public class UnlockManager : MonoBehaviour {
       [SerializeReference] private IProposition unlockCondition;

       public bool CanUnlock() {
           return unlockCondition.Evaluate();
       }
   }
   ```

3. To share a tree, add `PropositionComp` to a scene object or create a
   `PropositionSO` asset through *Create → RiseOn → Proposition → PropositionSO*.
   Build the tree in the holder, then select `External` in another tree and assign
   the holder as its source.

Every concrete managed proposition class needs `[Serializable]`. Renaming its
class, namespace or assembly changes its saved type identity; follow the
[extension and migration guide](Runtime/README.md).

### Restrict the types in a tree

Add `[AllowedPropositionTypes(...)]` to a root field of type
`[SerializeReference] IProposition`, `SerRef<IProposition>` or
`ListSerRef<IProposition>`. Supply concrete types or marker interfaces; the policy
uses assignability and follows nested `Formula` and `Not` nodes. Include every
structural node you want to allow:

```csharp
using RiseOn.Proposition;
using UnityEngine;

public class RestrictedCondition : MonoBehaviour {
    [SerializeReference, AllowedPropositionTypes(typeof(HasCoins),
        typeof(PropositionFormula), typeof(PropositionNot),
        typeof(PropositionTrue), typeof(PropositionFalse), typeof(PropositionExternal))]
    private IProposition condition;
}
```

This example uses `HasCoins` from the quick start. The policy restricts
`IProposition` types; it does not restrict the formula's choice of connective.

The Inspector reports disallowed existing nodes at the root field, with operand
or `Not` paths and asset paths or component IDs when following `External`.
Validation follows an `External` source even if the `External` node itself is
disallowed. It reports cycles, stops following the cyclic edge and checks shared
nodes once per root, without calling `Evaluate()` or modifying stored data.

Open the reported holder to fix its tree for each field that references it. A
field without the attribute keeps its existing picker behavior; a shared asset
does not acquire a global policy. Validation follows the package's `Formula`,
`Not`, `External` and holder types. Custom leaf implementations remain responsible
for their own internal data.

## Components

| Area | Contents | Guide |
|---|---|---|
| Runtime contracts | `IProposition`, `Proposition`, extension and serialization rules | [Runtime](Runtime/README.md) |
| Built-in nodes and holders | `Formula`, connectives, `Not`, constants, `External`, `PropositionComp` and `PropositionSO` | [Building and sharing trees](Runtime/Concretes/README.md) |

## Change log

See [CHANGELOG.md](CHANGELOG.md).

## License

MIT; see [LICENSE.md](LICENSE.md).

