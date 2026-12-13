using HarmonyLib;

using PaintBrush.Brush;

namespace PaintBrush.Patches;

/// <summary>
/// The game copies the piece aimed at with Shift+middle-click, by selecting it in the tool's pieces. The brush has
/// none of them, so it would only say "Missing requirement". With the brush out, Shift+middle-click copies the
/// piece's colour instead (see <see cref="BrushTools.UpdateRemove"/>).
/// </summary>
[HarmonyPatch(typeof(Player), "CopyPiece")]
internal static class Player_CopyPiece_Patch
{
    [HarmonyPrefix]
    private static bool Prefix(Player __instance, ref bool __result)
    {
        if (!BrushTools.IsEquipped(__instance))
        {
            return true;
        }

        __result = false;
        return false;
    }
}
