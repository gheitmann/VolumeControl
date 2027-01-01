# VolumeControl for MediaPortal 1.39

## Original project

- Original repository: https://www.team-mediaportal.com/extensions/plugins/system-utilities/volume-control
- Original author(s): Alexander Gola (Micropolis)
- Licence: No licence information was published in the original extension listing; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Adjust the Windows master volume and mute state.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\VolumeControl.dll` to `<MediaPortal>\plugins\windows\VolumeControl.dll`.
3. Use a skin that provides `VolumeControl.xml` (the maintained MediaPortal 1.39
   skins do); the MPE1 installs only the plugin DLL.
4. Enable **VolumeControl** in the MediaPortal plugins list.

## Keys

- `LEFT/RIGHT`: 2 % steps
- `UP/DOWN`: 10 % steps
- `OK`: toggle mute
- `BACK`: leave the window

## Skins

See `SKINNING.md` for control IDs. The window layout is maintained by the
skin projects; the plugin package ships no skin files.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (VolumeControl, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![VolumeControl - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![VolumeControl - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![VolumeControl - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![VolumeControl - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
