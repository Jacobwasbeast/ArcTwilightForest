using System;
using System.Collections.Generic;
using ArcTwilightForest.Progression;
using ArcTwilightForest.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Network;

namespace ArcTwilightForest.Rendering.Progression;

internal sealed class LockedArea
{
    private const int FancyRange = 10;
    private const int FastRange = 5;
    private const int GuardGap = 4;
    private const int RefreshRate = 10;

    private BlockPos _center;
    private LockView _view;
    private uint[] _sparkles = Array.Empty<uint>();

    internal static LockedArea[] All { get; } = new LockedArea[GameNetworkManager.MaxLocalPlayers];

    internal int Range { get; private set; }
    internal bool HasSparkles { get; private set; }
    internal List<LockedColumn> Columns { get; } = new();
    internal int X => _center.X - Range;
    internal int Y => _center.Y - Range;
    internal int Z => _center.Z - Range;
    internal int Width => Range * 2 + 1;

    internal static void Tick(Minecraft client)
    {
        for (int i = 0; i < All.Length; ++i)
        {
            Player player = client.LocalPlayers[i];
            if (player?.Level == null || player.Level.Dimension is not TwilightDimension ||
                !ProgressionRule.Binds(player))
                All[i] = null;
            else
                (All[i] ??= new LockedArea()).Refresh(player);
        }
    }

    internal uint GetSparkles(int stepX, int stepZ) => _sparkles[stepZ * Width + stepX];

    private void Refresh(Player player)
    {
        var center = new BlockPos(player);
        LockView view = LockView.Of(player);
        if (center == _center && view == _view && player.TickCount % RefreshRate != 0)
            return;
        _center = center;
        _view = view;
        Range = Minecraft.UseFancyGraphics() ? FancyRange : FastRange;
        FindColumns(player);
        FindSparkles();
    }

    private void FindColumns(Player player)
    {
        Columns.Clear();
        for (int x = X; x < X + Width; ++x)
        {
            for (int z = Z; z < Z + Width; ++z)
            {
                if (BiomeLock.Find(player.Level, new BlockPos(x, 0, z), player) is { } found)
                    Columns.Add(new LockedColumn(x, z, found.Penalty.Kind));
            }
        }
    }

    private void FindSparkles()
    {
        if (_sparkles.Length != Width * Width)
            _sparkles = new uint[Width * Width];
        Array.Clear(_sparkles);
        HasSparkles = false;
        foreach (GuardedBox piece in _view.Boxes)
        {
            if (piece.IsGuarded)
                HasSparkles |= Mark(piece.Box, GuardGap, true);
        }

        if (!HasSparkles)
            return;
        foreach (GuardedBox piece in _view.Boxes)
        {
            if (!piece.IsGuarded)
                Mark(piece.Box, 0, false);
        }
    }

    private bool Mark(BoundingBox box, int gap, bool isShown)
    {
        int bottom = Math.Max(box.Y0 - gap - Y, 0);
        int top = Math.Min(box.Y1 + gap - Y, Range * 3);
        int lowX = Math.Max(box.X0 - gap - X, 0);
        int highX = Math.Min(box.X1 + gap - X, Width - 1);
        int lowZ = Math.Max(box.Z0 - gap - Z, 0);
        int highZ = Math.Min(box.Z1 + gap - Z, Width - 1);
        if (bottom > top || lowX > highX || lowZ > highZ)
            return false;
        uint heights = (uint)((1UL << top + 1) - (1UL << bottom));
        for (int z = lowZ; z <= highZ; ++z)
        {
            for (int x = lowX; x <= highX; ++x)
            {
                if (isShown)
                    _sparkles[z * Width + x] |= heights;
                else
                    _sparkles[z * Width + x] &= ~heights;
            }
        }

        return true;
    }
}
