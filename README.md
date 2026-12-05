# VolumeControl for MediaPortal 1.39

Adjust the Windows master volume and mute state.

## Install

The release page provides an MPE1 (recommended) and a ZIP for manual install.

1. Close MediaPortal.
2. Copy `Plugins\Windows\VolumeControl.dll` to `<MediaPortal>\plugins\windows\VolumeControl.dll`.
3. The MPE1 installs skin files for DefaultWideHD, Backdrop, Titan, Apollo and
   PureVisionHD plus a generic fallback for every other installed skin.
4. Enable **VolumeControl** in the MediaPortal plugins list.

## Keys

- `LEFT/RIGHT`: 2 % steps
- `UP/DOWN`: 10 % steps
- `OK`: toggle mute
- `BACK`: leave the window

## Skins

See `SKINNING.md` for control IDs. The generic fallback uses bundled panel/focus
PNGs and `font12`, so the plugin also runs on skins without a dedicated layout.

## Build

```powershell
.\build.ps1 -MediaPortalPath "C:\Program Files\Team MediaPortal\MediaPortal"
```

## Licence

GNU GPL v3. See `LICENSE`.
