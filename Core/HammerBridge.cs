using System;
using System.Collections.Generic;
using System.Reflection;

using BepInEx.Bootstrap;

namespace PaintBrush.Core;

/// <summary>
/// <para>
/// BetterHammer, if it's installed: the pieces selected for copying, and a piece's type (its build menu category).
/// BetterHammer's public BetterHammerApi is found through its plugin when first needed, so PaintBrush doesn't
/// reference it, and everything here works without it: no selection, and types from the game's own usage tags.
/// </para>
/// <para>
/// This is the other half of BetterHammer's PaintBridge, which reads and writes paint through PaintBrush's PaintApi.
/// </para>
/// </summary>
internal static class HammerBridge
{
    internal const string BetterHammerGuid = "javidahmed64592.betterhammer";
    private const string ApiType = "BetterHammer.Api.BetterHammerApi";

    private static bool _looked;
    private static Func<List<Piece>> _selection;
    private static Func<Piece, bool> _isSelected;
    private static Func<Piece, int> _typeOf;
    private static Action _showSelection;
    private static Func<bool> _movingOrPlacingCopy;

    /// <summary>
    /// The game's usage tags from the most specific, as BetterHammer's build menu orders them: a piece's type is the
    /// first one it has. Only used without BetterHammer, which also applies its menu's rules.
    /// </summary>
    private static readonly Piece.UsageTagFlags[] Priority =
    [
        Piece.UsageTagFlags.Stairs, Piece.UsageTagFlags.Doors, Piece.UsageTagFlags.Floor, Piece.UsageTagFlags.Wall,
        Piece.UsageTagFlags.Roof, Piece.UsageTagFlags.Architecture, Piece.UsageTagFlags.Lighting, Piece.UsageTagFlags.Storage,
        Piece.UsageTagFlags.Crafting, Piece.UsageTagFlags.Furniture, Piece.UsageTagFlags.Transport, Piece.UsageTagFlags.Defense,
        Piece.UsageTagFlags.Seasonal, Piece.UsageTagFlags.Decor, Piece.UsageTagFlags.Feasts, Piece.UsageTagFlags.Meads,
        Piece.UsageTagFlags.Food, Piece.UsageTagFlags.Stacks, Piece.UsageTagFlags.Building, Piece.UsageTagFlags.Misc,
    ];

    internal static bool Available
    {
        get
        {
            Find();
            return _selection != null;
        }
    }

    /// <summary>The pieces selected with BetterHammer that still exist; empty without it.</summary>
    internal static List<Piece> Selection()
    {
        return Available ? _selection() : [];
    }

    internal static bool IsSelected(Piece piece)
    {
        return piece != null && Available && _isSelected(piece);
    }

    /// <summary>
    /// The piece's type: BetterHammer's build menu category, or without it the first of the game's usage tags in
    /// BetterHammer's order. Equal numbers mean the same type.
    /// </summary>
    internal static int TypeOf(Piece piece)
    {
        if (piece == null)
        {
            return 0;
        }

        if (Available)
        {
            return _typeOf(piece);
        }

        foreach (Piece.UsageTagFlags flag in Priority)
        {
            if ((piece.m_usage & flag) != 0)
            {
                return (int)flag;
            }
        }

        return (int)piece.m_usage;
    }

    /// <summary>
    /// Whether BetterHammer's placement ghost is pieces being moved or a saved copy being placed, not a new piece. Only
    /// known with a BetterHammer that has it in its API; false otherwise.
    /// </summary>
    internal static bool MovingOrPlacingCopy()
    {
        return Available && _movingOrPlacingCopy != null && _movingOrPlacingCopy();
    }

    /// <summary>Keeps BetterHammer's selection glowing this frame, while the brush is out to paint it.</summary>
    internal static void ShowSelection()
    {
        if (Available)
        {
            _showSelection();
        }
    }

    private static void Find()
    {
        if (_looked)
        {
            return;
        }

        _looked = true;
        if (!Chainloader.PluginInfos.TryGetValue(BetterHammerGuid, out BepInEx.PluginInfo info) || info.Instance == null)
        {
            return;
        }

        Type api = info.Instance.GetType().Assembly.GetType(ApiType);
        MethodInfo selection = api?.GetMethod("Selection", BindingFlags.Public | BindingFlags.Static);
        MethodInfo isSelected = api?.GetMethod("IsSelected", BindingFlags.Public | BindingFlags.Static);
        MethodInfo typeOf = api?.GetMethod("TypeOf", BindingFlags.Public | BindingFlags.Static);
        MethodInfo showSelection = api?.GetMethod("ShowSelection", BindingFlags.Public | BindingFlags.Static);
        if (selection == null || isSelected == null || typeOf == null || showSelection == null)
        {
            Jotunn.Logger.LogInfo("BetterHammer is installed without the API for painting its selection; update BetterHammer to paint selected pieces.");
            return;
        }

        _isSelected = (Func<Piece, bool>)Delegate.CreateDelegate(typeof(Func<Piece, bool>), isSelected);
        _typeOf = (Func<Piece, int>)Delegate.CreateDelegate(typeof(Func<Piece, int>), typeOf);
        _showSelection = (Action)Delegate.CreateDelegate(typeof(Action), showSelection);
        _selection = (Func<List<Piece>>)Delegate.CreateDelegate(typeof(Func<List<Piece>>), selection);

        // Added to the API later, so it may be missing.
        MethodInfo moving = api.GetMethod("IsMovingOrPlacingCopy", BindingFlags.Public | BindingFlags.Static);
        if (moving != null)
        {
            _movingOrPlacingCopy = (Func<bool>)Delegate.CreateDelegate(typeof(Func<bool>), moving);
        }
    }
}
