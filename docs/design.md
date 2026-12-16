# Paint Brush: Design

What the mod is meant to be, how its parts fit together, and what was decided on the way. How each part works in detail is in the comments of its class.

## Aim

Colour a base without changing what it's made of: painted wood still looks like wood. Painting should be as quick as building, and feel like the hammer.

It belongs with BetterHammer and BetterHoe. What the three share is in the [ModKit guide](https://github.com/javidahmed64592/Valheim-ModKit/blob/main/docs/source/guide/building-mods.rst).

## How It Works

1. **The brush** (`Brush/`) is never in the inventory. `PhantomBrush` puts an item copied from the hammer in the player's hand, with a piece table of its own and one tool, a copy of the hammer's Repair. That tool aims at built pieces without a placement ghost, and `Player.Repair` is patched to paint instead.
2. **A click** goes to `BrushTools`. `ReachOf` decides which pieces it's for: the one aimed at, the connected ones, one type, or BetterHammer's selection. Painting, clearing, the preview and the key hints all use that same answer.
3. **The paint** (`Painting/`) is one int in the piece's saved data: colour and strength. `PaintedPieces` sees the change and gives the piece's renderers painted copies of their materials.
4. **The menu** (`UI/`) fills the game's build menu with a colour picker, as there is only one tool to choose. `Palettes/` has the saved colours.

### Why the Texture Is Repainted

The game's piece shader can only multiply its texture by a colour, which darkens but never lightens. So the paint is put into a copy of the texture, and the piece gets a copy of its material with that texture. Setting it through a property block per material didn't show.

Light paints glared in daylight, so bright colours are toned down, and so is the grain's contrast (the constants in `PaintTextures`).

Painted materials stay for 10 seconds after their last use, because the fragments of a destroyed piece still use them. Freeing them at once turned the fragments pink.

## Saved Data

| Where | What |
|---|---|
| The piece, `PaintBrush_Paint` | The paint as one int. 0 means none: clearing writes 0. |
| The character, `PaintBrush_...` | Colour, recent colours, palette in use and "paint as you build" |
| `BepInEx/config/javidahmed64592.paintbrush.palettes.json` | The player's palettes, shared by all characters |

Players and servers without the mod keep the piece's number untouched and see the piece as vanilla. That's why the mod isn't required (`NotEnforced`).

## Decisions

- **Anyone with access to a ward's area may paint in it**, like building.
- **`O` takes out the brush.** `P`, `B` and `N` were taken by the author's other mods.
- **Left-click paints and middle-click clears**, as the hammer builds and removes. There used to be tools for clearing and for picking a colour. They're gone, so the brush never has to change tools.
- **`Shift+Middle-Click` copies a colour**, as the hammer copies a piece. On a piece without paint it takes the piece's vanilla colour.
- **A whole piece has one colour.** Painting parts of a piece was dropped.
- **Clicking a piece in BetterHammer's selection paints the whole selection.** Any other piece is painted alone.
- **"Paint as you build" stays on until it's turned off**, and leaves alone a piece that already has paint, such as a copy placed with BetterHammer.
- **Built-in palettes are made in code and never saved**, so they can't be changed, only duplicated. A player's own palettes can be locked, and changing a locked one asks first.
- **No shared undo with the hammer and hoe.** Each tool keeps its own history; a shared one would surprise players who switch between tools.
- **The icon shows a flat brush part-way through a stroke.** A round brush with a wavy stroke looked like drawing freehand.
- **The words are "vanilla colour"** for a piece's own colour.

## Other Mods

- **BetterHammer** calls `Api/PaintApi.cs` to keep the paint of pieces it copies and moves, and `Core/HammerBridge.cs` reads its selection and piece types. Both sides find the other through BepInEx's plugin list and reflection, so neither needs the other. Types fall back to the game's own categories.
- **BetterHammer and ghosts:** each mod only changes the paint it put on a placement ghost itself. "Paint as you build" does so in `LateUpdate`, after BetterHammer, and not while the hammer moves or places a copy.
- **BetterHammer finds hammers by name**, so no item or table here may have "hammer" in its name.
- **Valheim Performance Optimizations** draws pieces in batches and ignores their materials. It leaves out pieces with a property it doesn't know, so painted pieces get one (`_PaintBrushPainted`).

## Ideas, Not Planned

- A preview for clearing
- Testing with a gamepad
