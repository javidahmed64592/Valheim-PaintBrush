using PaintBrush.Brush;

using UnityEngine;

namespace PaintBrush.Painting;

/// <summary>
/// <para>
/// Paint as you build: with the brush menu's toggle on, each piece you build takes the brush's colour, and the
/// placement ghost shows it first. Only the piece you chose to build is painted; a saved copy BetterHammer places
/// keeps its own paint, as does a piece built after copying a painted one (BetterHammer paints it first).
/// </para>
/// <para>
/// The piece is painted when the game's Player.PlacePiece has finished making it, so anything else that paints new
/// pieces has been first; a piece that has paint by then is left as it is.
/// </para>
/// </summary>
internal static class AutoPaint
{
    /// <summary>Without it, the brush menu's toggle does nothing and pieces are built unpainted.</summary>
    public const string Feature = "Paint as you build";

    /// <summary>The piece the local player chose to build, while Player.PlacePiece runs for it.</summary>
    private static Piece _placing;

    /// <summary>The piece that PlacePiece made from it.</summary>
    private static Piece _placed;

    /// <summary>The ghost this class painted, and the paint it gave it.</summary>
    private static GameObject _ghost;
    private static PaintColor? _applied;

    /// <summary>Before Player.PlacePiece: whether the piece being placed is the one the player chose.</summary>
    public static void BeforePlace(Player player, Piece piece)
    {
        _placed = null;
        _placing = BrushState.AutoPaint && player == Player.m_localPlayer && piece != null && piece == player.GetSelectedPiece()
            ? piece
            : null;
    }

    /// <summary>After Piece.SetCreator, which PlacePiece calls on the piece it made.</summary>
    public static void OnCreated(Piece piece)
    {
        if (_placing != null && piece != null && Utils.GetPrefabName(piece.gameObject) == _placing.gameObject.name)
        {
            _placed = piece;
        }
    }

    /// <summary>After Player.PlacePiece: paints the new piece, unless something already has.</summary>
    public static void AfterPlace()
    {
        Piece piece = _placed;
        _placing = null;
        _placed = null;
        if (!PaintedPieces.CanPaint(piece) || !PaintedPieces.StoredPaint(piece).IsNone)
        {
            return;
        }

        PaintColor paint = BrushState.Paint;
        PaintStore.Write(piece.m_nview, paint);
        PaintedPieces.OnPaintWritten(piece, paint);
    }

    /// <summary>
    /// Every frame, late so it comes after other mods' Update: shows the brush's paint on the placement ghost while the
    /// toggle is on, for a piece of the game's that can be painted. A ghost that already shows other paint
    /// (BetterHammer's, for a copied piece) is left alone, as is BetterHammer's ghost for moving pieces or placing a
    /// saved copy.
    /// </summary>
    public static void UpdateGhost(Player player)
    {
        GameObject ghost = player != null ? player.m_placementGhost : null;
        if (ghost != _ghost)
        {
            _ghost = ghost;
            _applied = null;
        }

        if (ghost == null)
        {
            return;
        }

        PaintColor current = GhostPaint.Current(ghost);
        bool ours = _applied.HasValue && current == _applied.Value;
        if (!Wanted(player))
        {
            if (ours)
            {
                GhostPaint.Show(ghost, PaintColor.None);
            }

            _applied = null;
            return;
        }

        // Paint that isn't ours is someone else's (BetterHammer's copied paint), so it stays.
        if (!current.IsNone && !ours)
        {
            return;
        }

        PaintColor paint = BrushState.Paint;
        if (current != paint)
        {
            GhostPaint.Show(ghost, paint);
        }

        _applied = paint;
    }

    /// <summary>The toggle is on, and the player is building one of the game's pieces that takes paint.</summary>
    private static bool Wanted(Player player)
    {
        if (!BrushState.AutoPaint || !SafePatcherOn() || !player.InPlaceMode() || player.InRepairMode()
            || Core.HammerBridge.MovingOrPlacingCopy())
        {
            return false;
        }

        Piece selected = player.GetSelectedPiece();
        return selected != null
            && ZNetScene.instance != null
            && ZNetScene.instance.GetPrefab(selected.gameObject.name) == selected.gameObject
            && PaintedPieces.SampleTexture(selected, out _, out _);
    }

    private static bool SafePatcherOn()
    {
        return Core.SafePatcher.IsOn(Feature);
    }
}
