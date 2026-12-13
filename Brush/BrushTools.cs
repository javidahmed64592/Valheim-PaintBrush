using System.Collections.Generic;
using System.Globalization;

using PaintBrush.Core;
using PaintBrush.History;
using PaintBrush.Painting;

using UnityEngine;

namespace PaintBrush.Brush;

/// <summary>Which pieces a click paints or clears (see <see cref="BrushTools.ReachOf"/>).</summary>
internal enum Reach
{
    /// <summary>The piece aimed at.</summary>
    Piece = 0,

    /// <summary>Alt: every piece connected to it.</summary>
    Connected = 1,

    /// <summary>Alt+Ctrl: the touching pieces of its type.</summary>
    Type = 2,

    /// <summary>Alt+Ctrl+Shift: every piece of its type in the connected build.</summary>
    TypeInBuild = 3,

    /// <summary>The pieces selected with BetterHammer, when the aimed piece is one of them.</summary>
    Selection = 4,
}

internal enum BrushTool
{
    None = 0,
    Paint = 1,
}

/// <summary>
/// What the brush does when it's used on a piece.
/// </summary>
internal static class BrushTools
{
    public static bool IsEquipped(Player player)
    {
        return player != null && BrushPrefabs.IsBrushTable(player.GetRightItem()?.m_shared?.m_buildPieces);
    }

    /// <summary>
    /// The tool selected in the brush menu, or None when the brush isn't out.
    /// </summary>
    public static BrushTool Selected(Player player)
    {
        return IsEquipped(player) && player.InPlaceMode() ? ToolOf(player.m_buildPieces?.GetSelectedPiece()) : BrushTool.None;
    }

    public static BrushTool ToolOf(Piece piece)
    {
        return piece == null
            ? BrushTool.None
            : piece.gameObject.name switch
            {
                BrushPrefabs.PaintToolName => BrushTool.Paint,
                _ => BrushTool.None,
            };
    }

    /// <summary>
    /// Called instead of vanilla's repair when a brush tool is used. Returns false for anything that isn't a
    /// brush tool, so vanilla repairs as usual.
    /// </summary>
    public static bool TryUse(Player player, ItemDrop.ItemData toolItem, Piece toolPiece)
    {
        BrushTool tool = ToolOf(toolPiece);
        if (tool == BrushTool.None || player != Player.m_localPlayer)
        {
            return false;
        }

        Piece target = player.GetHoveringPiece();
        if (target == null)
        {
            return true;
        }

        Apply(player, toolItem, target, BrushState.Paint);
        return true;
    }

    /// <summary>
    /// Middle-click clears the paint, as the hammer's left-click builds and middle-click removes: left-click paints,
    /// middle-click takes it off, and Alt does either to every connected piece. Shift+Middle-Click copies the piece's
    /// colour instead, as the hammer's copies a piece (see <see cref="CopyColour"/>). Paced like the left click.
    /// </summary>
    public static void UpdateRemove(Player player)
    {
        if (Keys.Blocked() || Hud.IsPieceSelectionVisible() || Hud.InRadial() || ZInput.IsGamepadActive()
            || Selected(player) == BrushTool.None || !ZInput.GetButtonDown("Remove")
            || Time.time - player.m_lastToolUseTime < player.m_placeDelay)
        {
            return;
        }

        ItemDrop.ItemData toolItem = player.GetRightItem();
        Piece target = player.GetHoveringPiece();
        if (toolItem == null || target == null)
        {
            return;
        }

        if (Copying)
        {
            CopyColour(player, target);
            return;
        }

        player.m_lastToolUseTime = Time.time;
        Apply(player, toolItem, target, PaintColor.None);
    }

    /// <summary>
    /// Whether middle-click copies a colour now: Shift without Alt (Alt+Shift reaches further, as in BetterHammer).
    /// </summary>
    internal static bool Copying => Keys.Shift && !Keys.Alt;

    /// <summary>
    /// Paints the aimed piece with `paint`, or clears it for None, along with the other pieces the click reaches (see
    /// <see cref="ReachOf"/>).
    /// </summary>
    private static void Apply(Player player, ItemDrop.ItemData toolItem, Piece target, PaintColor paint)
    {
        if (!PaintedPieces.CanPaint(target))
        {
            player.Message(MessageHud.MessageType.Center, "$paintbrush_msg_cannot_paint");
            return;
        }

        if (!PrivateArea.CheckAccess(target.transform.position))
        {
            return;
        }

        Reach reach = ReachOf(target);
        PaintColor previous = PaintedPieces.StoredPaint(target);
        if (reach == Reach.Piece && previous == paint)
        {
            return;
        }

        List<Piece> pieces = reach == Reach.Piece ? [target] : Reached(player, target, reach, paint);
        if (pieces.Count == 0)
        {
            return;
        }

        List<PaintHistory.Change> changes = [];
        foreach (Piece piece in pieces)
        {
            PaintColor before = PaintedPieces.StoredPaint(piece);
            changes.Add(new PaintHistory.Change(piece.m_nview.GetZDO().m_uid, before, paint));
            PaintStore.Write(piece.m_nview, paint);
            PaintedPieces.OnPaintWritten(piece, paint);
        }

        PaintHistory.Record(changes);
        if (!paint.IsNone)
        {
            BrushState.AddRecent();
        }

        player.FaceLookDirection();
        player.m_zanim.SetTrigger(toolItem.m_shared.m_attack.m_attackAnimation);
        Aim(player, target, out Vector3 point, out Vector3 normal);
        PaintSplash.Play(point, normal, paint.IsNone ? previous : paint);
    }

    /// <summary>
    /// Which pieces a click on `target` reaches, with the modifiers held now. The keys are BetterHammer's for
    /// selecting: Alt for every connected piece, Alt+Ctrl for the touching pieces of the target's type, Alt+Ctrl+Shift
    /// for every piece of its type in the connected build. Without Alt, a piece selected with BetterHammer reaches the
    /// whole selection.
    /// </summary>
    internal static Reach ReachOf(Piece target)
    {
        return (Keys.Alt, Keys.Ctrl, Keys.Shift) switch
        {
            (true, true, true) => Reach.TypeInBuild,
            (true, true, false) => Reach.Type,
            (true, false, _) => Reach.Connected,
            _ when HammerBridge.IsSelected(target) => Reach.Selection,
            _ => Reach.Piece,
        };
    }

    /// <summary>
    /// Every piece a click on `target` reaches, before checking which can be painted: a piece's type is its build menu
    /// category (see <see cref="HammerBridge.TypeOf"/>).
    /// </summary>
    internal static List<Piece> Gather(Piece target, Reach reach, out bool limited)
    {
        limited = false;
        int type = reach is Reach.Type or Reach.TypeInBuild ? HammerBridge.TypeOf(target) : 0;
        bool SameType(Piece piece)
        {
            return HammerBridge.TypeOf(piece) == type;
        }

        return reach switch
        {
            Reach.Connected => ConnectedPieces.Find(target, out limited),
            Reach.Type => ConnectedPieces.Find(target, out limited, SameType),
            Reach.TypeInBuild => ConnectedPieces.Find(target, out limited).FindAll(SameType),
            Reach.Selection => HammerBridge.Selection(),
            _ => [target],
        };
    }

    /// <summary>
    /// The pieces a click reaches that the brush can paint, aren't behind someone else's ward and would change. Says
    /// how many, and when the search stopped at Max Connected Pieces or warded pieces were left out.
    /// </summary>
    private static List<Piece> Reached(Player player, Piece target, Reach reach, PaintColor paint)
    {
        List<Piece> pieces = [];
        int warded = 0;
        List<Piece> found = Gather(target, reach, out bool limited);
        for (int i = 0; i < found.Count; i++)
        {
            Piece piece = found[i];
            if (!PaintedPieces.CanPaint(piece) || PaintedPieces.StoredPaint(piece) == paint)
            {
                continue;
            }

            if (!PrivateArea.CheckAccess(piece.transform.position, 0f, flash: false))
            {
                warded++;
                continue;
            }

            pieces.Add(piece);
        }

        string count = pieces.Count.ToString(CultureInfo.InvariantCulture);
        string message = (reach, paint.IsNone) switch
        {
            (Reach.Selection, true) => "$paintbrush_msg_cleared_selection",
            (Reach.Selection, false) => "$paintbrush_msg_painted_selection",
            (Reach.Type or Reach.TypeInBuild, true) => "$paintbrush_msg_cleared_type",
            (Reach.Type or Reach.TypeInBuild, false) => "$paintbrush_msg_painted_type",
            (_, true) => "$paintbrush_msg_cleared_connected",
            _ => "$paintbrush_msg_painted_connected",
        };
        player.Message(MessageHud.MessageType.TopLeft, Localization.instance.Localize(message, count));
        if (limited)
        {
            player.Message(MessageHud.MessageType.TopLeft, Localization.instance.Localize(
                "$paintbrush_msg_connected_limit", ConnectedPieces.MaxPieces.ToString(CultureInfo.InvariantCulture)));
        }

        if (warded > 0)
        {
            player.Message(MessageHud.MessageType.TopLeft, Localization.instance.Localize(
                "$paintbrush_msg_connected_warded", warded.ToString(CultureInfo.InvariantCulture)));
        }

        return pieces;
    }

    /// <summary>
    /// Takes the colour of a piece as the brush's colour: its paint (colour and strength) if it's painted, otherwise
    /// its vanilla colour (the average of its texture, keeping the strength). Only reads, so it works on any piece,
    /// wards or not.
    /// </summary>
    private static void CopyColour(Player player, Piece target)
    {
        PaintColor stored = PaintedPieces.StoredPaint(target);
        Color32 color;
        if (stored.IsNone)
        {
            if (!PaintedPieces.SampleTexture(target, out Texture texture, out bool cutout))
            {
                player.Message(MessageHud.MessageType.Center, "$paintbrush_msg_cannot_copy");
                return;
            }

            color = PaintTextures.AverageColor(texture, cutout);
            BrushState.SetColor(color);
            player.Message(MessageHud.MessageType.TopLeft,
                Localization.instance.Localize("$paintbrush_msg_copied_vanilla", BrushState.ToHex(color)));
        }
        else
        {
            color = stored.Color;
            BrushState.SetColor(color);
            BrushState.SetStrength(Mathf.RoundToInt(stored.Strength / 2.55f));
            player.Message(MessageHud.MessageType.TopLeft,
                Localization.instance.Localize("$paintbrush_msg_copied", BrushState.ToHex(color), BrushState.Strength.ToString(CultureInfo.InvariantCulture)));
        }
    }

    /// <summary>
    /// Where the player is aiming on the piece, found the way the game finds the piece under a build tool; the
    /// piece's centre, facing the camera, if the ray doesn't hit it.
    /// </summary>
    private static void Aim(Player player, Piece target, out Vector3 point, out Vector3 normal)
    {
        Transform camera = GameCamera.instance != null ? GameCamera.instance.transform : null;
        if (camera != null
            && Physics.Raycast(camera.position, camera.forward, out RaycastHit hit, 50f, player.m_removeRayMask)
            && hit.collider.GetComponentInParent<Piece>() == target)
        {
            point = hit.point;
            normal = hit.normal;
            return;
        }

        point = target.transform.position;
        normal = camera != null ? -camera.forward : Vector3.up;
    }
}
