# SNES-plt

A portable Windows management application based on [Hakchi2 CE](https://github.com/TeamShinkansen/Hakchi2-CE).

## Build

The GitHub Actions workflow in `.github/workflows/portable-build.yml` imports the upstream source (including its submodules), restores NuGet packages, builds on a Windows runner, and publishes a portable ZIP artifact.

Run it from **Actions → SNES-plt portable build → Run workflow**. The workflow also runs on pushes to `main`.

## Device use

Connect a supported NES/SNES Classic or other supported mini console with a data-capable USB cable. Device detection and supported operations depend on the console model, driver, and required boot/recovery mode. Back up the original kernel before making firmware changes.

## Games and firmware

Use legally obtained game dumps. Firmware/kernel operations can modify console storage; follow the application's backup and recovery prompts. Do not disconnect the console during a write or flash operation.

## Upstream attribution and licensing

This project incorporates TeamShinkansen's Hakchi2 CE source and its submodules. Upstream copyright, license, and attribution notices are retained. See the upstream project for its licensing terms and history: https://github.com/TeamShinkansen/Hakchi2-CE
