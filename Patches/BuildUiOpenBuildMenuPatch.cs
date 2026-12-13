using HarmonyLib;

using PaintBrush.Core;

using PaintBrush.UI;

namespace PaintBrush.Patches;

/// <summary>
/// Fits the menu to the brush as it opens, after BetterHammer has sized it: see <see cref="PaintPanel.MenuOpened"/>.
/// Without it the window is fitted a frame later.
/// </summary>
[HarmonyPatch(typeof(BuildUi), nameof(BuildUi.OpenBuildMenu))]
[Feature(Feature)]
internal static class BuildUi_OpenBuildMenu_Patch
{
    public const string Feature = "Brush menu size";

    [HarmonyPostfix]
    [HarmonyPriority(Priority.Last)]
    [HarmonyAfter("javidahmed64592.betterhammer")]
    private static void Postfix(BuildUi __instance)
    {
        PaintPanel.MenuOpened(__instance);
    }
}
