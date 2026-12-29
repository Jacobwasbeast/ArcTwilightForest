using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Maps;

internal static class LandmarkMarks
{
    internal const int Kinds = (int)Landmark.QuestIsland;
    private const int FirstIcon = 100;
    private const int FirstId = 0x4000000;
    private const int RegionMask = 0xff;
    private const int RegionBits = 8;
    private const int Upright = 180;
    private const int PixelsPerMap = 128;
    private const string SavedKey = "ForestLandmarks";
    private const int SavedWidth = 4;

    private static readonly MapDecorationType[] s_types = CreateTypes();

    internal static MapDecorationType Find(int icon) => IsLandmark(icon) ? s_types[icon - FirstIcon] : null;

    internal static bool TryGetKind(MapDecoration mark, out Landmark kind, out bool isConquered)
    {
        int icon = (int)mark.GetImg();
        kind = (Landmark)((icon - FirstIcon) % Kinds);
        isConquered = icon >= FirstIcon + Kinds;
        return IsLandmark(icon);
    }

    internal static void AddNear(MapItemSavedData map, Level level, double x, double z, int reach)
    {
        int scale = 1 << map.Scale;
        int step = LandmarkGrid.RegionChunks;
        int chunkX = (int)x >> 4;
        int chunkZ = (int)z >> 4;
        int around = reach / (step << 4) + 1;
        for (int i = -around; i <= around; ++i)
        for (int j = -around; j <= around; ++j)
        {
            BlockPos center = LandmarkGrid.GetNearestCenter(chunkX + i * step, chunkZ + j * step);
            int pixelX = (center.X - map.XCenter) / scale + PixelsPerMap / 2;
            int pixelZ = (center.Z - map.ZCenter) / scale + PixelsPerMap / 2;
            if (pixelX is >= 0 and < PixelsPerMap && pixelZ is >= 0 and < PixelsPerMap &&
                map.Colors[pixelX + pixelZ * PixelsPerMap] != 0)
                Add(map, level, center);
        }
    }

    internal static void Save(MapItemSavedData map, CompoundTag tag)
    {
        int count = 0;
        foreach (MapDecoration mark in map.DecorationsById.Values)
            count += mark.Id >= FirstId ? 1 : 0;
        if (count == 0)
            return;
        var saved = new int[count * SavedWidth];
        int at = 0;
        foreach (MapDecoration mark in map.DecorationsById.Values)
        {
            if (mark.Id < FirstId)
                continue;
            saved[at++] = mark.Id;
            saved[at++] = (int)mark.GetImg();
            saved[at++] = mark.GetX();
            saved[at++] = mark.GetY();
        }

        tag.PutIntArray(SavedKey, saved);
    }

    internal static void Load(MapItemSavedData map, CompoundTag tag)
    {
        int[] saved = tag.GetIntArray(SavedKey);
        for (int i = 0; i + SavedWidth <= saved.Length; i += SavedWidth)
            if (Find(saved[i + 1]) is { } type)
                map.DecorationsById[saved[i]] = new MapDecoration(type, (sbyte)saved[i + 2], (sbyte)saved[i + 3],
                    Upright * 16 / 360, saved[i], false);
    }

    private static bool IsLandmark(int icon) => icon is >= FirstIcon and < FirstIcon + Kinds * 2;

    private static void Add(MapItemSavedData map, Level level, BlockPos center)
    {
        int id = FirstId | (center.X >> 8 & RegionMask) << RegionBits | center.Z >> 8 & RegionMask;
        bool isConquered = LandmarkConquests.IsConquered(level, center);
        if (map.DecorationsById.TryGetValue(id, out MapDecoration known) &&
            (!isConquered || (int)known.GetImg() >= FirstIcon + Kinds))
            return;
        Landmark kind = LandmarkPicker.Pick(level, center.X >> 4, center.Z >> 4);
        if ((int)kind >= Kinds)
            return;
        map.AddDecoration(s_types[(int)kind + (isConquered ? Kinds : 0)], level, id, center.X, 0.0, center.Z, Upright,
            false);
        map.SetDirty();
    }

    private static MapDecorationType[] CreateTypes()
    {
        var types = new MapDecorationType[Kinds * 2];
        for (int i = 0; i < types.Length; ++i)
            types[i] = new MapDecorationType(FirstIcon + i, true, false, -1);
        return types;
    }
}
