# Skinning VolumeControl

The plugin loads `GUIGraphicsContext.Skin + "\VolumeControl.xml"`.

## Installation strategy

The MPE1 installs polished files for Backdrop, Titan and Apollo, per-skin
layouts for all 26 selectable MediaPortal 1.39 skins (scaled from the generic
layout to the skin reference resolution), and a generic fallback via
`GenericSkinFile` into every other installed skin. Stock files on DefaultWideHD,
LCARS, PureVisionHD 1080 and PureVisionHD 1080 XMAS 2026 are protected with
`NeverOverwrite`; aMPed imports `aMPed.settings.xml`.

The generic fallback uses `font12`; missing fonts fall back to MediaPortal's
debug font. Bundled assets: `VolumeControl_panel.png` and `VolumeControl_focus.png`.

## Window ID

`3362`

## Controls

- `4` `label` – header
- `5` `label` – volume percentage / mute
- `6` `label` – text volume bar
- `7` `label` – status

## Customising

Copy `Skins\Generic\VolumeControl.xml` to the skin folder, adjust positions/fonts/textures,
and keep the control IDs and types unchanged.
