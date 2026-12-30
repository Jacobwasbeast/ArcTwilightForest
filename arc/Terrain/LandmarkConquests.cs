using System.Collections.Generic;
using Arc.Api.Saving;
using Arc.Api.World;
using ArcTwilightForest.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Terrain;

public sealed class LandmarkConquests : VersionedSavedData
{
    private const string Name = "twilightforest_conquests";
    private const string Key = "centers";

    private readonly HashSet<BlockPos> _centers = new();

    private LandmarkConquests(string id) : base(id)
    {
    }

    protected override int Version => 1;

    internal static bool IsConquered(Level level, BlockPos center) =>
        level is ServerLevel server && Get(server)._centers.Contains(center);

    internal static void Conquer(Level level, HomeArea home, Landmark kind)
    {
        if (!home.IsIn(level) || level is not ServerLevel server ||
            level.Dimension.GetDimensionType() != TwilightWorld.Forest)
            return;
        BlockPos spot = home.Center.Value;
        BlockPos center = LandmarkGrid.GetNearestCenter(spot.X >> 4, spot.Z >> 4);
        if (LandmarkPicker.Pick(level, center.X >> 4, center.Z >> 4) != kind)
            return;
        Set(server, center, true);
    }

    internal static void Set(ServerLevel level, BlockPos center, bool isConquered)
    {
        LandmarkConquests conquests = Get(level);
        if (isConquered ? conquests._centers.Add(center) : conquests._centers.Remove(center))
            conquests.SetDirty();
    }

    protected override void Read(CompoundTag tag)
    {
        int[] saved = tag.GetIntArray(Key);
        for (int i = 0; i + 1 < saved.Length; i += 2)
            _centers.Add(new BlockPos(saved[i], 0, saved[i + 1]));
    }

    protected override void Write(CompoundTag tag)
    {
        var saved = new int[_centers.Count * 2];
        int at = 0;
        foreach (BlockPos center in _centers)
        {
            saved[at++] = center.X;
            saved[at++] = center.Z;
        }

        tag.PutIntArray(Key, saved);
    }

    private static LandmarkConquests Get(ServerLevel level) =>
        PersistentStateManager.GetOrCreate(level, Name, id => new LandmarkConquests(id));
}
