# Reviewing Proposition

Read the [contribution rules](../CONTRIBUTING.md) and [pinned RiseOn process](https://github.com/riseongamestudio/upm/blob/3e7b6ad00d5cec42a6cc8aeae0413d229fa3d0d1/CONTRIBUTING.md). Each workflow and tooling input use the same immutable pin. Only maintainers update it after reviewing the tooling diff. PR/push lint has read-only permissions and receives no secrets.

Create report directories outside the repository. Use Python 3.11+ and the pinned requirements. Run the caller checks against both the working tree and immutable candidate, using `riseongamestudio/Proposition`. Preserve C# bytes, GUIDs, assembly/Odin boundaries, dependencies and English docs. Count changes require minimum zero and zero/positive boundaries for both connective types. Unity tests use separate projects with the exact Core/Serialization closure; never use a game project. Lint does not replace Inspector or UI acceptance.
