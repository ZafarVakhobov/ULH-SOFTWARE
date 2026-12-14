# Uzbek Latin Helper 2.0.1

Windows desktop application for careful conversion from legacy Uzbek Latin/Cyrillic spelling to the updated Uzbek Latin alphabet.

## Target platform
- Windows 10 / 11
- Microsoft Office and LibreOffice document workflows
- EXE installer (Inno Setup)
- WPF / C# / .NET 10

## Repository layout
- `src/ULH.Core` — deterministic text rules, tokenization, language-classifier contracts.
- `src/ULH.Desktop` — WPF desktop shell and user settings.
- `tests/ULH.Core.Tests` — automated tests for conversion rules and protected spans.
- `docs` — architecture and implementation decisions.

## Build
Build on a Windows machine with the .NET 10 SDK:

```powershell
dotnet restore .\UzbekLatinHelper.sln
dotnet build .\UzbekLatinHelper.sln -c Release
dotnet test .\UzbekLatinHelper.sln -c Release
dotnet publish .\src\ULH.Desktop\ULH.Desktop.csproj -c Release -r win-x64 --self-contained true
```

The current first milestone is the conversion core and desktop shell. Keyboard hooks, language dictionaries, Office package editing, PDF export, and installer integration are separate milestones and are not represented as complete yet.

## Current implementation status
The initial scaffold includes a conservative conversion engine, a small seed lexicon, protected URL/email/code token handling, a basic WPF shell, unit-test source, and an Inno Setup template. It is not yet a production-ready language recognizer or a complete application. In particular, the seed lexicon is intentionally small: ambiguous words remain unchanged to avoid damaging foreign text.
