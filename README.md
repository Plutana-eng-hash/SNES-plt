# SNES-plt

SNES-plt is a portable Windows frontend for managing a Nintendo SNES Classic Edition, built on the device-management code from [Hakchi2 CE](https://github.com/TeamShinkansen/Hakchi2-CE).

## Current target

- Nintendo SNES Classic Edition / Super Famicom Classic.
- Windows 10/11 x64.
- USB data connection to the console (a charge-only cable will not work).

## Portable application

The GitHub Actions workflow builds `SNES-plt.exe` and publishes `SNES-plt-portable.zip`. Extract the ZIP and run the EXE. The portable package creates these folders beside the application:

- `games/` — game files staged for management.
- `backups/` — console backups; keep copies somewhere else too.
- `firmware/` — user-supplied firmware/update images.
- `modules/` — add-on packages.
- `logs/` — diagnostic logs.

The underlying Hakchi application already provides game import, library management, synchronization, console communication, kernel backup/restore, and compatible module installation. Device operations remain model- and mode-dependent; follow the in-app instructions and do not unplug the console during writes.

## Build

1. Open **Actions → SNES-plt portable build**.
2. Select **Run workflow** (or push to `main`).
3. Wait for the Windows build to finish.
4. Download the `SNES-plt-portable` artifact and extract it.

The workflow imports the Hakchi2 CE source and required submodules, applies SNES-plt application branding, restores packages, builds the Windows Forms application, and packages the portable output.

## Firmware and recovery safety

SNES-plt uses Hakchi-compatible kernel and module workflows; it does not ship a replacement console firmware image. Back up the original kernel before modifying the console. Only use firmware and modules intended for the exact SNES Classic hardware/region. A wrong image or interrupted flash can make the console unbootable. Keep the original backup outside the console and do not proceed if the application cannot identify the connected device correctly.

## Games

Import games you own or have the legal right to use. Game compatibility, file formats, metadata, and artwork depend on the console's supported emulators and the underlying Hakchi tools.

## Upstream source and notices

This project incorporates Hakchi2 CE by Team Shinkansen and its dependencies. Upstream license, copyright, and attribution notices are retained. See the upstream project and included notices for terms: https://github.com/TeamShinkansen/Hakchi2-CE
