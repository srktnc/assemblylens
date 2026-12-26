# Contributing to AssemblyLens

Include a small reproducer and the expected result with each bug report. Replace private assets with synthetic examples. Keep public API changes documented and add a regression test.

Run from the repository root with .NET 10 installed.

```sh
dotnet run --project tests -c Release
dotnet pack src -c Release -o build
```

Pull requests run the same checks on Linux, macOS and Windows.
