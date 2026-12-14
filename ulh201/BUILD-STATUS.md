# Build status — Uzbek Latin Helper 2.0.1

This repository is an engineering scaffold, not a completed production release.

## Windows build automation added
- `.github/workflows/windows-build.yml` builds on a Windows GitHub Actions runner, runs tests, publishes a self-contained x64 app, compiles the Inno Setup installer, and uploads the installer as a workflow artifact.
- `scripts/Build-Windows.ps1` provides the equivalent local Windows build sequence.
- The official mascot is downloaded from `https://ulh-online.uz/mascot.png` during the Windows build and validated as a PNG. No substitute mascot is used.

## Important
The current application still does not implement global keyboard conversion, clipboard monitoring/preview/history, production-grade multilingual recognition, Office document conversion, or PDF export. The current file-picker handler is a placeholder. Do not distribute this scaffold as a finished product until those modules are implemented and tested.

## How the EXE installer will be produced
Push this project to a GitHub repository, then run the `Windows build and installer` workflow from the Actions tab. Download the `UzbekLatinHelper-2.0.1-Windows-x64-Installer` artifact from a successful run. A successful workflow is required before calling the installer tested.
