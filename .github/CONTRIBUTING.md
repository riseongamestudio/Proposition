# Reviewing Proposition changes

Follow the root [contribution guide](../CONTRIBUTING.md) and the [pinned RiseOn rules](https://github.com/riseongamestudio/upm/blob/6d334afd277a72a5e6a8afefeaa502de2e718e6f/CONTRIBUTING.md).

The lint and release callers use the same immutable tooling revision. Only maintainers update the pin after reviewing its diff. PR/push lint has read-only permissions and receives no secrets.

Use Python 3.11+ and the pinned requirements in a private UPM checkout. Create report directories outside the package repository, then check both the working tree and committed source using the commands in the root guide. Lint does not replace Inspector validation: changes to `count` need minimum-zero and zero/positive boundary checks for both connectives. Run Unity only in an authorized disposable test project, with a timeout and Core/Serialization packages matching the dependency closure. Do not use a game project as a fixture.
