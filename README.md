[![CI](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-paintbrush/ci.yml?branch=main&style=flat-square&label=CI&logo=github)](https://github.com/javidahmed64592/valheim-paintbrush/actions/workflows/ci.yml)
[![Package](https://img.shields.io/github/actions/workflow/status/javidahmed64592/valheim-paintbrush/package.yml?branch=main&style=flat-square&label=Package&logo=github)](https://github.com/javidahmed64592/valheim-paintbrush/actions/workflows/package.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)

# PaintBrush

Paint your buildings: a paint brush, taken out with one key, colours built pieces in any shade and strength, and clears them back to vanilla. Only players with the mod see the paint.

![Painted Pieces](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/painted_pieces.png)

- **Paint brush**: Press `O` to take out the brush, and again to put it away. It doesn't need to be crafted or carried.
- **Paint and clear**: `Left-Click` paints any piece built by a player and `Middle-Click` clears it back to vanilla, as the hammer builds and removes. The piece shows the paint while you aim at it, and a splash of paint lands where you click.
- **Colour picker**: Choose any colour and how strongly it covers the piece in the brush menu, with shades of it to pick from.
- **Palettes**: Save colours by dragging them onto a palette, switch between palettes, build on the built-in ones, and share them with a code.
- **Wood and stone stay wood and stone**: The paint keeps the grain and texture of every piece, and dark pieces can still be painted light.
- **Copy colour**: `Shift+Middle-Click` takes the colour of any piece, painted or not, as the hammer copies a piece.
- **Connected pieces**: Paint or clear a whole building in one click with `Alt+Left-Click` or `Alt+Middle-Click`, or just one type of piece in it with `Ctrl` too, such as all its stairs.
- **Paint as you build**: Tick it in the brush menu and the pieces you build come out in the brush's colour.
- **Works with BetterHammer**: Click a piece you selected with [BetterHammer](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHammer/) to paint or clear the whole selection.
- **Undo and redo**: Undo painting with `Ctrl+Z` and redo it with `Ctrl+Y`.

## Building With BetterHammer, BetterHoe and PaintBrush

These three mods are made to be used together to build tidy bases that look the way you want, and they work the same way: the same modifier keys, the same keyhints and the same grid.

- **[BetterHammer](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHammer/)** builds and arranges: a sectioned build menu, a build grid, and selecting, copying and moving pieces, including every piece of one type.
- **[BetterHoe](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHoe/)** shapes the ground on the same grid: mark the ground under a building selected with the hammer and level it in one click, with `Shift` snapping the height to the hammer's grid.
- **[PaintBrush](https://thunderstore.io/c/valheim/p/Aestelwen/PaintBrush/)** colours it all: paint the hammer's selection, one type of piece, or every piece as you build it.

Each one works on its own, and the parts that use another turn on when it's installed.

## Paint Menu

`Right-Click` with the brush out opens the brush menu.

![Paint Menu](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/paint_menu.png)

- **Paint as you build**, under the colour square: while it's ticked, every piece you build takes the brush's colour, and the placement ghost shows it first.

Choose a colour with the colour square and hue bar, the R, G and B sliders, or by typing its numbers or hex code. To use a colour you see on a piece, close the menu and `Shift+Middle-Click` the piece.
**Strength** blends between the piece's own colour and the paint: low strength tints it, 100% covers it.

The **Shades** row shows darker and lighter shades of the selected colour.
**Recent** shows the colours you last painted with.

### Palettes

A palette holds 24 saved colours, and the slot matching your current colour has a gold outline.
Step through your palettes with the arrows on either side of its name, or click the name to pick one from a list.

| Key | Action |
|---|---|
| `Left-Click` a swatch | Use a palette, shade or recent colour. |
| Drag a colour onto a palette slot | Save it there. Any swatch can be dragged, including the current colour bar. |
| Drag a palette colour onto another slot | Swap the two. |
| Drag a palette colour off the palette | Remove it. |
| `Shift+Left-Click` a palette slot | Save the current colour there. |
| `Right-Click` a palette slot | Empty it. |

Click the padlock next to the name to lock one of your palettes, so it can't be changed by accident. While it's locked, anything that would change it, including renaming and deleting it, asks you to unlock it first. Built-in palettes are always locked.

### Palette Menu

The `⋯` button next to the palette's name opens the palette menu.

![Palette Menu](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/preset_options.png)

- **New** makes an empty palette and asks for its name.
- **Rename** changes the name of one of your palettes.
- **Duplicate** makes a copy of the palette in use, which you can then change.
- **Copy code** puts the palette in the clipboard as one line of text, such as `PB1:Banners:7A1F1F,B5651D,...`, to send to a friend.
- **Paste code** adds a palette from a code in the clipboard.
- **Delete** removes one of your palettes. Click it twice, as a deleted palette can't be brought back.

### Built-in Palettes

The mod comes with four built-in palettes. They can't be changed, renamed or deleted, so to make one your own, **Duplicate** it and edit the copy.

| Banners | Earth & wood |
|---|---|
| ![Banners](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/presets_banners.png) | ![Earth & wood](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/presets_earth_wood.png) |
| **Stone & metal** | **Vivid** |
| ![Stone & metal](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/presets_stone_metal.png) | ![Vivid](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/presets_vivid.png) |

### Saving

Your palettes are shared by all your characters and saved in `BepInEx/config/javidahmed64592.paintbrush.palettes.json`, which can be edited by hand while the game is closed.
Each character remembers which palette it used, and saves its own colour and recent colours.

## Painting

| Key | Action |
|---|---|
| `Left-Click` | Paint the piece you aim at with the brush's colour and strength. |
| `Middle-Click` | Clear the paint from the piece you aim at, so it looks vanilla again. |
| `Shift+Middle-Click` | Copy the colour of the piece you aim at: its paint and strength, or its vanilla colour if it isn't painted. While `Shift` is held, the piece shows its own colour. |
| `Alt+Left-Click` | Paint the piece and every piece connected to it. Hold `Alt` to preview it first. |
| `Alt+Middle-Click` | Clear the paint from the piece and every piece connected to it. |
| `Alt+Ctrl+Left-Click` / `Middle-Click` | Paint or clear the touching pieces of the same type, such as one staircase or one floor. |
| `Alt+Ctrl+Shift+Left-Click` / `Middle-Click` | Paint or clear every piece of the same type in the connected build, such as all the stairs in a house. |
| `Ctrl+Z` | Undo the last painting or clearing. |
| `Ctrl+Y` | Redo the last painting or clearing you undid. |

- Painting needs access to the area, like building: pieces inside someone else's ward can't be painted, and `Alt` leaves them out.
- A piece's type is its build menu category (floors, walls, stairs, furniture and so on), as in BetterHammer, so floors made of different pieces count as one type. Without BetterHammer, the game's own categories are used.
- With pieces selected in BetterHammer, clicking one of them paints or clears the whole selection, which glows while the brush is out. Other pieces are painted one at a time as usual.
- Paint as you build only paints pieces you choose in the build menu: a saved copy placed with BetterHammer keeps its own paint, as does a piece copied with its paint.
- Pieces count as connected when they touch, as in [BetterHammer](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHammer/)'s connected selection. One click paints at most 1000 pieces by default.
- The history holds 50 actions by default and lasts until you log out.

## Keyhints

The keyhints follow the keys you hold, so they show what each key does right now rather than every combination at once. They're laid out the same way in [BetterHammer](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHammer/), [BetterHoe](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHoe/) and [PaintBrush](https://thunderstore.io/c/valheim/p/Aestelwen/PaintBrush/): the modifiers on the left, the mouse buttons along the bottom and every other key at the bottom right.

### Modifiers

`Left Alt` paints or clears every connected piece, adding `Ctrl` narrows it to one type of piece and `Shift` too to that type in the whole build, as BetterHammer selects. On its own, `Left Shift` makes middle-click copy a piece's colour, as the hammer copies a piece.

![Keyhints Modifiers](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/keyhints_modifiers.png)

### Mouse Buttons

Left-click paints, middle-click clears the paint (or copies the colour with `Shift`) and the scroll wheel zooms. Hold a modifier and they change to say what they reach, such as **Paint connected pieces** with `Alt`, or **Paint selection** while aiming at a piece selected with BetterHammer.

![Keyhints Mouse Buttons](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/keyhints_mouse.png)

### Other Keys

Undo and redo, shown while there's something to undo or redo.

![Keyhints Other Keys](https://github.com/javidahmed64592/Valheim-PaintBrush/raw/main/images/keyhints_keys.png)

## Configuration

Settings are in the BepInEx config file `javidahmed64592.paintbrush.cfg`: the keys, the largest size of painted textures (smaller saves memory, larger is sharper up close), the most pieces `Alt+Left-Click` paints at once, and how many actions can be undone.
Each keybind has a key and a `Modifier` (`None`, `Shift`, `Ctrl` or `Alt`), both picked from a list, so combos like Shift + B can be bound.
Changes saved to the file apply straight away; a new texture size applies to textures painted after the change.
`DisabledFeatures` under `[Debug]` is for testing: it turns parts of the mod off by name. Leave it empty to play normally.

## Compatibility

- The paint is saved on the pieces, but only players with the mod see it. Players without the mod, and servers, don't need it; they see the pieces as vanilla.
- Pieces from other mods can be painted if they use ordinary textures.
- Works with Valheim Performance Optimizations: painted pieces are drawn normally instead of in its batches, so they show their paint.
- Works alongside [BetterHammer](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHammer/) and [BetterHoe](https://thunderstore.io/c/valheim/p/Aestelwen/BetterHoe/): `B` takes out the hammer, `N` the hoe and `O` the brush.
- With BetterHammer 1.4.0 or later, paint goes wherever its pieces do: saved copies keep it, ghosts show it while moving or placing, and undo puts it back. Painting its selection, and pieces' types following its build menu, need BetterHammer 1.6.0 or later.
- Works with [BetterCamera](https://thunderstore.io/c/valheim/p/Aestelwen/BetterCamera/)'s photo mode: take out the brush there, or press `O`, to paint from the free camera.
- If a game update breaks part of the mod, that part turns off on its own and the log says which one; the rest keeps working.
- This mod has not been tested with a gamepad, only with keyboard and mouse.

## Uninstalling

The paint stays saved on the pieces, but nobody sees it without the mod, so it can be removed at any time. Reinstalling shows the paint again.

## License

This project is licensed under the MIT License - see the [LICENSE](https://github.com/javidahmed64592/Valheim-PaintBrush/blob/main/LICENSE) file for details.
