# VolumeControl for MediaPortal 1.39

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
