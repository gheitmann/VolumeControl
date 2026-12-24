# Skinning VolumeControl

The plugin loads `GUIGraphicsContext.Skin + "\VolumeControl.xml"`.

## Installation strategy

The plugin package ships only the plugin DLL and no `%Skin%` files. The
`VolumeControl.xml` layouts are maintained by the skin projects; Titan,
DefaultWideHD, Backdrop, Apollo and the other maintained MediaPortal 1.39 skins
carry a layout.

Maintained layouts reference `VolumeControl_panel.png` and
`VolumeControl_focus.png` and use `font12`.

## Window ID

`3362`

## Controls

- `4` `label` – header
- `5` `label` – volume percentage / mute
- `6` `label` – text volume bar
- `7` `label` – status

## Customising

Start from the `VolumeControl.xml` of a maintained skin project (or write a
layout that follows the control contract above), adjust positions, fonts and
textures, and keep the control IDs and types unchanged.
