using System;
using System.Collections.Generic;
using Arc.Api.Saving;
using Arc.Api.World;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Portals;

public sealed class PortalSites : VersionedSavedData
{
    private const string OverworldName = "twilightforest_portals_overworld";
    private const string ForestName = "twilightforest_portals_forest";
    private const string SharedName = "twilightforest_portals";
    private const int Coordinates = 3;

    private readonly List<BlockPos> _sites = new();

    private PortalSites(string id) : base(id)
    {
    }

    protected override int Version => 1;

    internal static PortalSites Get(ServerLevel level)
    {
        string name = level.Dimension.GetDimensionType() == TwilightWorld.Forest ? ForestName : OverworldName;
        return PersistentStateManager.Get(level, name, Create) ?? Start(level, name);
    }

    private static PortalSites Start(ServerLevel level, string name)
    {
        PortalSites sites = PersistentStateManager.GetOrCreate(level, name, Create);
        PortalSites shared = PersistentStateManager.Get(level, SharedName, Create);
        if (shared == null)
            return sites;
        foreach (BlockPos pos in shared._sites)
            sites.Add(pos);
        return sites;
    }

    private static PortalSites Create(string id)
    {
        return new PortalSites(id);
    }

    internal void Add(BlockPos pos)
    {
        if (_sites.Contains(pos))
            return;
        _sites.Add(pos);
        SetDirty();
    }

    internal BlockPos? FindNearest(Level level, int x, int z, int radius)
    {
        while (true)
        {
            int nearest = GetNearest(x, z, radius);
            if (nearest < 0)
                return null;
            BlockPos site = _sites[nearest];
            level.ChunkSource.Create(site.X >> 4, site.Z >> 4);
            if (level.GetBlockState(site).GetBlock() == TwilightPortals.Portal)
                return site;
            _sites.RemoveAt(nearest);
            SetDirty();
        }
    }

    protected override void Read(CompoundTag tag)
    {
        int[] sites = tag.GetIntArray("sites");
        for (int i = 0; i + Coordinates <= sites.Length; i += Coordinates)
            _sites.Add(new BlockPos(sites[i], sites[i + 1], sites[i + 2]));
    }

    protected override void Write(CompoundTag tag)
    {
        var sites = new int[_sites.Count * Coordinates];
        for (int i = 0; i < _sites.Count; ++i)
        {
            sites[i * Coordinates] = _sites[i].X;
            sites[i * Coordinates + 1] = _sites[i].Y;
            sites[i * Coordinates + 2] = _sites[i].Z;
        }

        tag.PutIntArray("sites", sites);
    }

    private int GetNearest(int x, int z, int radius)
    {
        int nearest = -1;
        int best = radius + 1;
        for (int i = 0; i < _sites.Count; ++i)
        {
            int distance = Math.Max(Math.Abs(_sites[i].X - x), Math.Abs(_sites[i].Z - z));
            if (distance >= best)
                continue;
            nearest = i;
            best = distance;
        }

        return nearest;
    }
}
