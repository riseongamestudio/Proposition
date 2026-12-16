# Building and sharing proposition trees

[← RiseOn.Proposition](../../README.md)

## Test all relevant branches

Keep a leaf proposition's `Evaluate()` method a pure query: it must not change
state or depend on how many times it is called. Connectives can short-circuit
before evaluating every operand. Test both successful and failed conditions to
find missing operands in branches that rarely run.

## Choose a shared holder

Use `PropositionComp` to share a tree among callers in the same scene. For reuse
across scenes, create a `PropositionSO` asset through
*Create → RiseOn → Proposition → PropositionSO*. Shared assets cannot reference
objects belonging to a scene.

Both holders are concrete classes. Each stores its own tree in a
`[SerializeReference]` field. An `External` node stores a `SerObject<IProposition>`
reference to the holder; it does not copy the holder's tree into each caller.

After editing a shared holder, retest every caller because they all use the same
tree. An inline tree stored directly on an individual owner belongs to that
owner instead.
