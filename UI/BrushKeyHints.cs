using System;
using System.Collections.Generic;
using System.Linq;

using PaintBrush.Brush;
using PaintBrush.Core;
using PaintBrush.History;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

using Object = UnityEngine.Object;

namespace PaintBrush.UI;

/// <summary>
/// <para>
/// The key hints while the brush is out, in three sections laid out the same way as BetterHammer's and BetterHoe's:
/// the modifiers at the left edge just below the hotbar, the mouse buttons along the bottom (the game's own row,
/// relabelled), and every other key at the bottom right, just above the mouse row.
/// </para>
/// <para>
/// The hints follow the modifier keys held: each modifier has a row saying what it does with the selected tool
/// (Left Alt for connected pieces, Left Shift for the eyedropper's vanilla colour), and the mouse row says what each
/// button does with the modifiers held now: left-click uses the tool, middle-click clears the paint. The scroll wheel's hint says it zooms, as the brush's tools have nothing
/// to rotate. The game's hints that do nothing with the brush (snap, copy, favourite) are hidden.
/// </para>
/// <para>
/// The panels are built from clones of the vanilla hint parts. A hint that doesn't apply right now is invisible but
/// keeps its row, so nothing moves. Everything vanilla is put back when the brush is put away.
/// </para>
/// </summary>
internal static class BrushKeyHints
{
    private const string ContainerName = "PaintBrush_KeyHints";
    private const string UndoKey = "@undo";
    private const string RedoKey = "@redo";
    private const float LabelFontSize = 16f;
    private const float KeyHeight = 32f;
    private const float RowSpacing = 12f;

    /// <summary>
    /// The left panel's label column is at least this wide, so its keys start in the same place in all three mods.
    /// The layout is shared with BetterHammer and BetterHoe (row spacing and height, the left panel's place and label
    /// width, the right panel's place), so the panels stay put when switching tools.
    /// </summary>
    private const float LeftLabelMinWidth = 230f;

    /// <summary>
    /// Space between the right panel and the vanilla row under it.
    /// </summary>
    private const float Gap = 12f;

    /// <summary>
    /// The left panel's top left corner, in HUD units from the screen's top left corner, as BetterHammer's and
    /// BetterHoe's: lined up with the hotbar's left edge, with room for the top-left messages under it.
    /// </summary>
    private static readonly Vector2 LeftPanelOffset = new(16f, 190f);

    /// <summary>
    /// Which panel a hint is in.
    /// </summary>
    private enum Side { Left = 0, Right = 1 }

    private sealed class Hint
    {
        public Side Side = Side.Right;
        public string[] Keys;

        /// <summary>
        /// The hint's label token for the selected tool, or null to hide it.
        /// </summary>
        public Func<BrushTool, string> Label;
        public CanvasGroup Group;
        public TextMeshProUGUI LabelText;
        public string ShownLabel;
    }

    /// <summary>
    /// Top to bottom on each side: the modifiers on the left, every other key on the right.
    /// </summary>
    private static readonly List<Hint> Hints =
    [
        new Hint
        {
            Side = Side.Left,
            Keys = ["Left Alt"],
            Label = _ => "$paintbrush_hint_mode_connected",
        },
        new Hint { Side = Side.Left, Keys = ["Left Ctrl"], Label = _ => Keys.Alt ? "$paintbrush_hint_this_type" : null },
        new Hint { Side = Side.Left, Keys = ["$KEY_AltPlace"], Label = ShiftLabel },
        new Hint { Keys = [UndoKey], Label = _ => PaintHistory.CanUndo ? "$paintbrush_hint_undo" : null },
        new Hint { Keys = [RedoKey], Label = _ => PaintHistory.CanRedo ? "$paintbrush_hint_redo" : null },
    ];

    /// <summary>
    /// Every label each panel's hints can show, so its label column is made wide enough for all of them.
    /// </summary>
    private static readonly string[][] PanelLabels =
    [
        ["$paintbrush_hint_mode_connected", "$paintbrush_hint_this_type", "$paintbrush_hint_whole_build", "$paintbrush_hint_pick_vanilla"],
        ["$paintbrush_hint_undo", "$paintbrush_hint_redo"],
    ];

    private sealed class VanillaHint
    {
        public GameObject Item;
        public TextMeshProUGUI Label;
        public string OriginalText;
        public bool Changed;
    }

    private static readonly string[] VanillaNames = ["Place", "Remove", "BuildMenu", "AltPlace", "Snap", "Copy", "rotate", "Favorite"];
    private static readonly Dictionary<string, VanillaHint> Vanilla = [];
    private static RectTransform _keyboard;
    private static RectTransform _screen;
    private static GameObject _container;
    private static RectTransform[] _stacks;
    private static bool _createFailed;
    private static bool _layoutDirty;

    /// <summary>
    /// Called after vanilla's KeyHints.UpdateHints.
    /// </summary>
    internal static void AfterUpdateHints(KeyHints keyHints)
    {
        // The hints live under the HUD, which is rebuilt with each world load.
        if (!ReferenceEquals(_keyboard, null) && _keyboard == null)
        {
            Reset();
        }

        BrushTool tool = BrushTools.Selected(Player.m_localPlayer);
        bool brush = tool != BrushTool.None
            && keyHints.m_buildHints != null
            && keyHints.m_buildHints.activeInHierarchy
            && !ZInput.IsGamepadActive();

        if (!brush)
        {
            Restore();
            SetContainerActive(false);
            return;
        }

        if (_keyboard == null && (_createFailed || !Create(keyHints)))
        {
            return;
        }

        Set("Place", true, PlaceLabel(tool));
        Set("Remove", true, RemoveLabel());
        Set("BuildMenu", true, "$paintbrush_hint_menu");
        Set("AltPlace", false, null);
        Set("Snap", false, null);
        Set("Copy", false, null);
        // The brush's tools are repair tools, which have no piece to rotate, so the game zooms the camera instead;
        // with the menu open the wheel scrolls the menu.
        Set("rotate", !Hud.IsPieceSelectionVisible(), "$paintbrush_hint_zoom");
        Set("Favorite", false, null);

        // The stack is for the world; the menu has its own hints.
        bool showStack = !Hud.IsPieceSelectionVisible();
        SetContainerActive(showStack);
        if (!showStack)
        {
            return;
        }

        foreach (Hint hint in Hints)
        {
            string label = hint.Label(tool);
            hint.Group.alpha = label != null ? 1f : 0f;
            if (label != null && label != hint.ShownLabel)
            {
                hint.ShownLabel = label;
                hint.LabelText.text = Localization.instance.Localize(label);
            }
        }

        if (_layoutDirty)
        {
            foreach (RectTransform stack in _stacks)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(stack);
            }

            _layoutDirty = false;
        }

        Align();
    }

    /// <summary>
    /// The place button with the modifiers held: connected pieces with Alt, and the vanilla colour with Shift for
    /// the eyedropper.
    /// </summary>
    private static string PlaceLabel(BrushTool tool)
    {
        return tool switch
        {
            BrushTool.Paint => ReachNow() switch
            {
                Reach.Connected => "$paintbrush_hint_paint_connected",
                Reach.Type => "$paintbrush_hint_paint_type",
                Reach.TypeInBuild => "$paintbrush_hint_paint_type_build",
                Reach.Selection => "$paintbrush_hint_paint_selection",
                _ => "$paintbrush_hint_paint",
            },
            _ when Keys.Shift && !Keys.Alt => "$paintbrush_hint_pick_vanilla",
            _ => "$paintbrush_hint_pick",
        };
    }

    /// <summary>Middle-click clears the paint from the pieces the click reaches, with any tool.</summary>
    private static string RemoveLabel()
    {
        return ReachNow() switch
        {
            Reach.Connected => "$paintbrush_hint_clear_connected",
            Reach.Type => "$paintbrush_hint_clear_type",
            Reach.TypeInBuild => "$paintbrush_hint_clear_type_build",
            Reach.Selection => "$paintbrush_hint_clear_selection",
            _ => "$paintbrush_hint_clear",
        };
    }

    /// <summary>What a click on the piece aimed at reaches now (see <see cref="BrushTools.ReachOf"/>).</summary>
    private static Reach ReachNow()
    {
        return BrushTools.ReachOf(Player.m_localPlayer != null ? Player.m_localPlayer.GetHoveringPiece() : null);
    }

    /// <summary>
    /// Left Shift: with Alt and Ctrl, every piece of the type in the build; without Alt, the eyedropper's vanilla
    /// colour.
    /// </summary>
    private static string ShiftLabel(BrushTool tool)
    {
        return (Keys.Alt, Keys.Ctrl) switch
        {
            (true, true) => "$paintbrush_hint_whole_build",
            (false, _) when tool == BrushTool.Pick => "$paintbrush_hint_pick_vanilla",
            _ => null,
        };
    }

    private static bool Create(KeyHints keyHints)
    {
        Transform keyboard = keyHints.m_buildHints.transform.Find("Keyboard");
        Transform copy = keyboard != null ? keyboard.Find("Copy") : null;
        Transform labelTemplate = copy != null ? copy.Find("Text") : null;
        Transform plusTemplate = copy != null ? copy.Find("Text (1)") : null;
        Transform keyTemplate = copy != null ? copy.Find("key_bkg") : null;
        HorizontalLayoutGroup rowLayout = copy != null ? copy.GetComponent<HorizontalLayoutGroup>() : null;
        if (labelTemplate == null || plusTemplate == null || keyTemplate == null || rowLayout == null)
        {
            _createFailed = true;
            Jotunn.Logger.LogWarning("Vanilla build key hints layout not as expected, not changing the brush's key hints.");
            return false;
        }

        Vanilla.Clear();
        foreach (string name in VanillaNames)
        {
            Transform item = keyboard.Find(name);
            if (item == null)
            {
                continue;
            }

            TextMeshProUGUI label = item.Find("Text")?.GetComponent<TextMeshProUGUI>();
            Vanilla[name] = new VanillaHint { Item = item.gameObject, Label = label, OriginalText = label != null ? label.text : null };
        }

        RectTransform container = new GameObject(ContainerName, typeof(RectTransform)).GetComponent<RectTransform>();
        container.SetParent(keyHints.m_buildHints.transform, false);
        RectTransform[] stacks = [CreateStack(container, Side.Left), CreateStack(container, Side.Right)];
        string longest = LongestLabel();

        foreach (Hint hint in Hints)
        {
            // A vanilla multi-key hint (for its row settings), emptied: a label, then a group with the keys.
            GameObject item = Object.Instantiate(copy.gameObject, stacks[(int)hint.Side], false);
            item.name = "PaintBrush_Hint";
            item.SetActive(true);
            for (int i = item.transform.childCount - 1; i >= 0; i--)
            {
                Object.DestroyImmediate(item.transform.GetChild(i).gameObject);
            }

            // Sized with the longest label first, so the column fits every label.
            hint.LabelText = AddText(labelTemplate, item.transform, longest);
            hint.LabelText.alignment = TextAlignmentOptions.Right;
            hint.ShownLabel = null;

            Transform keys = CreateKeyGroup(item.transform, rowLayout, hint.Side);
            string[] keyNames = ExpandShortcuts(hint.Keys);
            for (int i = 0; i < keyNames.Length; i++)
            {
                if (i > 0)
                {
                    _ = AddText(plusTemplate, keys, "+");
                }

                GameObject key = Object.Instantiate(keyTemplate.gameObject, keys, false);
                key.SetActive(true);
                key.GetComponentInChildren<TextMeshProUGUI>().text = Localization.instance.Localize(keyNames[i]);
            }

            hint.Group = item.GetComponent<CanvasGroup>() ?? item.AddComponent<CanvasGroup>();
        }

        foreach (RectTransform stack in stacks)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(stack);
        }

        EqualiseWidths();
        foreach (Hint hint in Hints)
        {
            hint.LabelText.text = "";
        }

        _container = container.gameObject;
        _stacks = stacks;
        _screen = (RectTransform)keyHints.GetComponentInParent<Canvas>().rootCanvas.transform;
        _keyboard = (RectTransform)keyboard;
        _layoutDirty = true;
        return true;
    }

    /// <summary>
    /// The right panel's bottom right corner sits just above the right end of the vanilla row. The left panel is at a
    /// fixed place near the screen's top left corner.
    /// </summary>
    private static void Align()
    {
        Vector3[] corners = new Vector3[4];
        _keyboard.GetWorldCorners(corners); // 0 = bottom left, 1 = top left, 2 = top right, 3 = bottom right
        HorizontalLayoutGroup layout = _keyboard.GetComponent<HorizontalLayoutGroup>();
        float right = layout != null ? layout.padding.right * _keyboard.lossyScale.x : 0f;
        _stacks[(int)Side.Right].position = new Vector3(corners[2].x - right, corners[2].y + (Gap * _keyboard.lossyScale.y), corners[2].z);

        _screen.GetWorldCorners(corners);
        Vector3 scale = _screen.lossyScale;
        _stacks[(int)Side.Left].position = new Vector3(corners[1].x + (LeftPanelOffset.x * scale.x),
            corners[1].y - (LeftPanelOffset.y * scale.y), corners[1].z);
    }

    /// <summary>
    /// One panel: the left one hangs down from its top left corner, the right one grows up from its bottom right.
    /// </summary>
    private static RectTransform CreateStack(RectTransform parent, Side side)
    {
        RectTransform stack = new GameObject(ContainerName + "_" + side, typeof(RectTransform)).GetComponent<RectTransform>();
        stack.SetParent(parent, false);
        stack.pivot = side == Side.Left ? new Vector2(0f, 1f) : new Vector2(1f, 0f);

        VerticalLayoutGroup layout = stack.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.spacing = RowSpacing;
        layout.childAlignment = side == Side.Left ? TextAnchor.UpperLeft : TextAnchor.LowerRight;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = stack.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        return stack;
    }

    /// <summary>
    /// The keys of a row in their own group, laid out like a vanilla hint, starting from the left.
    /// </summary>
    private static Transform CreateKeyGroup(Transform row, HorizontalLayoutGroup template, Side side)
    {
        GameObject group = new("Keys", typeof(RectTransform));
        group.transform.SetParent(row, false);
        HorizontalLayoutGroup layout = group.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = template.spacing;
        layout.childAlignment = side == Side.Left ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
        layout.childControlWidth = template.childControlWidth;
        layout.childControlHeight = template.childControlHeight;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        ((RectTransform)group.transform).sizeDelta = new Vector2(0f, KeyHeight);
        LayoutElement size = group.AddComponent<LayoutElement>();
        size.minHeight = size.preferredHeight = KeyHeight;
        return group.transform;
    }

    /// <summary>
    /// The left panel's labels get the width of its widest label (at least <see cref="LeftLabelMinWidth"/>) and its key
    /// boxes the width of its widest, so its keys line up in a column in the same place as BetterHammer's and
    /// BetterHoe's. The right panel's rows keep their own widths, right-aligned, as theirs do.
    /// </summary>
    private static void EqualiseWidths()
    {
        float labelWidth = LeftLabelMinWidth;
        float boxWidth = 0f;
        TextMeshProUGUI measure = Hints.Count > 0 ? Hints[0].LabelText : null;
        if (measure != null)
        {
            // The label with the most letters isn't always the widest, so measure every label.
            foreach (string token in PanelLabels[(int)Side.Left])
            {
                labelWidth = Mathf.Max(labelWidth, measure.GetPreferredValues(Localization.instance.Localize(token)).x);
            }
        }

        foreach (Hint hint in Hints)
        {
            if (hint.Side == Side.Left)
            {
                foreach (Transform box in KeyBoxes(hint))
                {
                    boxWidth = Mathf.Max(boxWidth, LayoutUtility.GetPreferredWidth((RectTransform)box));
                }
            }
        }

        foreach (Hint hint in Hints)
        {
            if (hint.Side != Side.Left)
            {
                continue;
            }

            SetWidth(hint.LabelText.gameObject, labelWidth);
            foreach (Transform box in KeyBoxes(hint))
            {
                LayoutElement layout = box.GetComponent<LayoutElement>() ?? box.gameObject.AddComponent<LayoutElement>();
                layout.minWidth = boxWidth;
            }
        }
    }

    /// <summary>The row's group of keys: its child that isn't the label.</summary>
    private static RectTransform KeyGroup(Hint hint)
    {
        Transform row = hint.Group.transform;
        return (RectTransform)(row.GetChild(0) == hint.LabelText.transform ? row.GetChild(1) : row.GetChild(0));
    }

    private static void SetWidth(GameObject part, float width)
    {
        LayoutElement layout = part.GetComponent<LayoutElement>() ?? part.AddComponent<LayoutElement>();
        layout.minWidth = width;
        layout.preferredWidth = width;
    }

    /// <summary>The boxed keys of a row (not the "+" between them).</summary>
    private static List<Transform> KeyBoxes(Hint hint)
    {
        List<Transform> boxes = [];
        foreach (Transform child in KeyGroup(hint))
        {
            if (child.GetComponent<Image>() != null)
            {
                boxes.Add(child);
            }
        }

        return boxes;
    }

    private static string LongestLabel()
    {
        string longest = "";
        foreach (string token in PanelLabels[0].Concat(PanelLabels[1]))
        {
            string text = Localization.instance.Localize(token);
            if (text.Length > longest.Length)
            {
                longest = text;
            }
        }

        return longest;
    }

    private static TextMeshProUGUI AddText(Transform template, Transform parent, string text)
    {
        GameObject clone = Object.Instantiate(template.gameObject, parent, false);
        clone.SetActive(true);

        // Vanilla labels can have a fixed width sized for their own text.
        LayoutElement fixedSize = clone.GetComponent<LayoutElement>();
        if (fixedSize != null)
        {
            Object.DestroyImmediate(fixedSize);
        }

        TextMeshProUGUI label = clone.GetComponent<TextMeshProUGUI>();
        label.enableAutoSizing = false;
        label.fontSize = LabelFontSize;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.text = text;
        return label;
    }

    /// <summary>
    /// The undo and redo keybinds as their modifier and key, named as the vanilla hints name them.
    /// </summary>
    private static string[] ExpandShortcuts(string[] keys)
    {
        List<string> expanded = [];
        foreach (string key in keys)
        {
            KeyBinding binding = key switch
            {
                UndoKey => PaintHistory.UndoKey,
                RedoKey => PaintHistory.RedoKey,
                _ => null,
            };
            if (binding == null)
            {
                expanded.Add(key);
            }
            else
            {
                expanded.AddRange(binding.HintKeys());
            }
        }

        return [.. expanded];
    }

    /// <summary>
    /// Sets a vanilla hint's visibility and, if `label` is given, its text.
    /// </summary>
    private static void Set(string name, bool active, string label)
    {
        if (!Vanilla.TryGetValue(name, out VanillaHint hint) || hint.Item == null)
        {
            return;
        }

        if (hint.Item.activeSelf != active)
        {
            hint.Item.SetActive(active);
            hint.Changed = true;
        }

        if (hint.Label == null || !active || label == null)
        {
            return;
        }

        string text = Localization.instance.Localize(label);
        if (hint.Label.text != text)
        {
            hint.Label.text = text;
            hint.Changed = true;
        }
    }

    private static void Restore()
    {
        foreach (VanillaHint hint in Vanilla.Values)
        {
            if (!hint.Changed || hint.Item == null)
            {
                continue;
            }

            hint.Item.SetActive(true);
            if (hint.Label != null)
            {
                hint.Label.text = hint.OriginalText;
            }

            hint.Changed = false;
        }
    }

    private static void SetContainerActive(bool active)
    {
        if (_container != null && _container.activeSelf != active)
        {
            _container.SetActive(active);
            _layoutDirty |= active;
        }
    }

    private static void Reset()
    {
        _keyboard = null;
        _container = null;
        _stacks = null;
        _screen = null;
        _createFailed = false;
        Vanilla.Clear();
        foreach (Hint hint in Hints)
        {
            hint.Group = null;
            hint.LabelText = null;
            hint.ShownLabel = null;
        }
    }
}
