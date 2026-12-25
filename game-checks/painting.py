"""Painting, clearing, and undoing it.

    devharness --profile Dev check game-checks/painting.py --use bin/Release/PaintBrush.dll
"""

import math
import time

MODS = ["PaintBrush"]

# Flat, open ground in the test world.
SITE = (-283, 283)
PIECE = "wood_floor"
LEFTOVERS = (PIECE,)


def before_each(game):
    """Start at noon on open ground, unnoticed, with a new floor that's built by the character and the brush in hand."""
    game.console("tod 0.5")
    game.console("env Clear")
    game.cheat("god", True)
    game.cheat("ghost", True)
    if not game.state()["takesInput"]:
        game.press("Escape")
    game.wait_until(lambda: game.state()["takesInput"], "the windows to close")
    if math.dist(game.state()["position"][::2], SITE) > 50:
        game.console(f"goto {SITE[0]} {SITE[1]}")
        game.wait_until(lambda: arrived(game), "the character to arrive", timeout=60)
        # The ground takes a moment to load around it.
        time.sleep(5)
    for prefab in LEFTOVERS:
        for left in game.find(prefab, radius=60):
            game.remove(left)
    game.move([SITE[0], 600, SITE[1]])
    game.console("nocost on")
    if not hammer(game):
        game.give("Hammer")
    if not hammer(game)["equipped"]:
        game.press(str(hammer(game)["slot"][0] + 1))
    game.wait_until(lambda: hammer(game)["equipped"] and game.state()["piece"], "the hammer to be in hand")
    game.select(PIECE)
    x, y, z = game.state()["position"]
    game.look_at([x + 2.5, y, z])
    time.sleep(0.5)
    game.controls.click("left")
    game.wait_until(lambda: game.find(PIECE), "the floor to be built")
    time.sleep(0.5)
    game.press("O")
    game.wait_until(lambda: not hammer(game)["equipped"], "the brush to be in hand instead of the hammer")
    time.sleep(0.5)
    game.look_at(game.find(PIECE)[0])
    time.sleep(0.5)


def arrived(game):
    """Whether the character is standing still at the site, after the teleport."""
    before = game.state()["position"]
    time.sleep(0.5)
    after = game.state()["position"]
    return math.dist(after[::2], SITE) < 5 and math.dist(before, after) < 0.01 and after[1] > 31


def hammer(game):
    """The hammer in the inventory, or None."""
    return next((item for item in game.state()["inventory"] if item["prefab"] == "Hammer"), None)


def paint(game):
    """The paint saved on the floor, 0 without any."""
    return game.saved(game.find(PIECE)[0], PaintBrush_Paint="int")["PaintBrush_Paint"] or 0


def check_paint_and_clear(game):
    """Left-Click paints the floor, and Middle-Click makes it vanilla again."""
    game.expect(paint(game) == 0, "a new floor to have no paint")
    game.controls.click("left")
    game.wait_until(lambda: paint(game) != 0, "the floor to be painted")
    time.sleep(0.5)
    game.controls.click("middle")
    game.wait_until(lambda: paint(game) == 0, "the paint to be cleared")


def check_undo_and_redo(game):
    """Ctrl+Z takes the paint off, and Ctrl+Y puts the same paint back."""
    game.controls.click("left")
    painted = game.wait_until(lambda: paint(game), "the floor to be painted")
    time.sleep(0.5)
    since = game.now()
    game.press("Ctrl+Z")
    game.wait_for_message("Undid painting 1", since)
    game.expect(paint(game) == 0, "undo to take the paint off")
    since = game.now()
    game.press("Ctrl+Y")
    game.wait_for_message("Redid painting 1", since)
    game.expect(paint(game) == painted, "redo to put the same paint back")


def check_copy_colour(game):
    """Shift+Middle-Click takes the colour of the piece."""
    game.controls.click("left")
    painted = game.wait_until(lambda: paint(game), "the floor to be painted")
    time.sleep(0.5)
    since = game.now()
    with game.controls.held("Shift"):
        time.sleep(0.15)
        game.controls.click("middle")
        time.sleep(0.15)
    game.wait_for_message(f"Copied #{(painted & 0xFFFFFFFF) >> 8:06X}", since)
