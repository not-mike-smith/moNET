# moNET

A small .NET 10 library, published to NuGet as `moNet.Outcome`. The namespace is `MoNet`.

## Before committing

```sh
dotnet build moNET.slnx
dotnet format moNET.slnx --verify-no-changes
dotnet test moNET.slnx
```

Warnings are errors, and CI also fails on formatting.

## Rules

- `ReadmeSnippets.cs` holds copies of the README's C# examples. Change both together.
- Never change or reuse a `FailureCategory` number. Give new members the next unused one.
- Pushing a `v*` tag publishes to NuGet. Release tags can't be moved or deleted.
- Changes reach `main` only through a PR with signed commits and a passing `build-and-test` check.

## Traps

- This repo uses SHA-256 commit ids. Some tools reject them, including `actions/checkout` and SourceLink. Test any new git-aware tool or GitHub Action before relying on it.
