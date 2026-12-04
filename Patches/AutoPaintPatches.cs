using HarmonyLib;

using PaintBrush.Core;
using PaintBrush.Painting;

namespace PaintBrush.Patches;

/// <summary>
/// Paint as you build: notes the piece the local player chose while the game places it, then paints the piece it
/// made (see <see cref="AutoPaint"/>).
/// </summary>
[HarmonyPatch(typeof(Player), nameof(Player.PlacePiece))]
[Feature(AutoPaint.Feature)]
internal static class Player_PlacePiece_AutoPaintPatch
{
    [HarmonyPrefix]
    private static void Prefix(Player __instance, Piece piece)
    {
        AutoPaint.BeforePlace(__instance, piece);
    }

    [HarmonyPostfix]
    private static void Postfix()
    {
        AutoPaint.AfterPlace();
    }
}

/// <summary>The piece Player.PlacePiece made, which it gives its creator.</summary>
[HarmonyPatch(typeof(Piece), nameof(Piece.SetCreator))]
[Feature(AutoPaint.Feature)]
internal static class Piece_SetCreator_AutoPaintPatch
{
    [HarmonyPostfix]
    private static void Postfix(Piece __instance)
    {
        AutoPaint.OnCreated(__instance);
    }
}
