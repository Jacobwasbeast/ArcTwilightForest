using System;
using System.Collections.Generic;
using ArcTwilightForest.Clouds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Weather;

internal sealed class CloudColumns
{
    internal const int Radius = 9;
    private const int RefreshRate = 10;

    private Level _level;

    internal List<CloudColumn> All { get; } = new();

    internal void Tick(Level level, Entity camera)
    {
        if (level == _level && camera.TickCount % RefreshRate != 0)
            return;
        _level = level;
        All.Clear();
        var center = new BlockPos(camera);
        for (int x = center.X - Radius; x <= center.X + Radius; ++x)
        {
            for (int z = center.Z - Radius; z <= center.Z + Radius; ++z)
                Scan(level, x, z, center.Y);
        }
    }

    private void Scan(Level level, int x, int z, int middle)
    {
        int highest = Math.Min(middle + Radius + CloudWeather.Reach, level.GetHeightmapHeight(x, z));
        bool isOpenBelow = false;
        for (int y = Math.Max(middle - Radius, 0); y <= highest; ++y)
        {
            var pos = new BlockPos(x, y, z);
            BlockState state = level.GetBlockState(pos);
            if (isOpenBelow && state.GetBlock() is CloudBlock cloud)
                Add(level, pos, cloud.Weather, middle);
            isOpenBelow = !CloudWeather.Stops(state);
        }
    }

    private void Add(Level level, BlockPos pos, CloudWeather weather, int middle)
    {
        CloudRain falling = weather.At(level, pos);
        if (falling == CloudRain.None)
            return;
        int bottom = Math.Max(CloudWeather.FindGround(level, pos).Y + 1, middle - Radius);
        int top = Math.Min(pos.Y, middle + Radius);
        if (top > bottom)
            All.Add(new CloudColumn(pos.X, pos.Z, bottom, top, falling, weather));
    }
}
