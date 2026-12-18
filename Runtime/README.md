# Integrating and extending propositions

[← RiseOn.Proposition](../README.md)

## Choose a storage type

Use `[SerializeReference] IProposition` for a component field that holds one
proposition. Use `ListSerRef<IProposition>` for a list with a separate type picker
for each element. Use `SerRef<IProposition>` when a wrapper is needed in a position
where field attributes cannot be applied, such as a container's type argument.
See the [SerRef guide](https://github.com/riseongamestudio/Serialization/blob/main/Runtime/SerRef/README.md).

## Extend the tree

Derive custom leaf propositions from `Proposition`; implement `IConnective` for a
custom connective. Apply `[Serializable]` to every concrete managed class,
including an empty class that closes a generic type: the attribute is not
inherited. Add `[TypeRegistryItem("Name")]` for a concise type-picker label.

To use a custom component or asset as a tree source, implement `IProposition`
directly on a `MonoBehaviour` or `ScriptableObject`, then reference it through
`External`.

## Preserve saved data

Renaming a class, namespace or assembly changes its managed-reference type
identity. Migrate that identity in the consuming project's scenes, prefabs and
assets, including prefab overrides, then verify saving and loading. Changing a
`[TypeRegistryItem]` label does not change the type identity. The package does not
provide migration attributes or compatibility aliases to retain old names.

When duplicating a managed-reference element, check whether both fields refer to
the same instance. To create independent propositions, add a new element and
select its type separately. For the underlying storage mechanism, see the
[SerRef guide](https://github.com/riseongamestudio/Serialization/blob/main/Runtime/SerRef/README.md).

## Check configuration before evaluation

Configure every formula's connective and operands, each `Not` child and each
`External` source. `[Required]` marks missing values in the Inspector; it does not
provide runtime validation. An incomplete branch can throw
`NullReferenceException` when evaluated. Keep leaf queries free of side effects
and [test all relevant branches](Concretes/README.md#test-all-relevant-branches).
