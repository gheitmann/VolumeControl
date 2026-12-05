# Skinning VolumeControl

The plugin loads `GUIGraphicsContext.Skin + "\VolumeControl.xml"`.

## Installation strategy

The MPE1 installs polished files for DefaultWideHD, Backdrop, Titan, Apollo and
PureVisionHD 1080 (including the XMAS variant), and a generic fallback via
`GenericSkinFile` into every other installed skin. Generic files use
`NeverOverwrite`, so skin-specific files win.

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
