using Arc.Api.Tags;
using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class SmallLakeFeature : Feature
{
    private const int Width = 16;
    private const int Height = 8;
    private const int Waterline = 4;
    private const int HalfWidth = 8;

    private static readonly Tag<Block> s_kept = TagRegistry.Block(TwilightRegistry.Id("small_lakes_dont_replace"));

    private readonly BlockState _fluid;
    private readonly BlockState _cover;
    private readonly BlockState _bank;

    internal SmallLakeFeature(BlockState fluid, BlockState cover, BlockState bank) : base(false)
    {
        _fluid = fluid;
        _cover = cover ?? fluid;
        _bank = bank;
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        if (origin.Y <= Waterline)
            return false;
        BlockPos corner = origin.Offset(-HalfWidth, -Waterline, -HalfWidth);
        bool[] basin = Dig(random);
        if (!CanHold(level, corner, basin))
            return false;
        for (int i = 0; i < basin.Length; ++i)
        {
            BlockPos pos = At(corner, i);
            if (!basin[i] || s_kept.Contains(level.GetBlock(pos)) || s_kept.Contains(level.GetBlock(pos.Above())))
                continue;
            int y = i % Height;
            BlockState fill = y >= Waterline ? GameBlocks.Air.DefaultBlockState :
                y == Waterline - 1 ? _cover : _fluid;
            ForestEdits.Set(level, pos, fill);
        }

        if (_bank != null)
            LineBank(level, random, corner, basin);
        return true;
    }

    private static bool[] Dig(Random random)
    {
        var basin = new bool[Width * Width * Height];
        int blobs = random.NextInt(4) + 4;
        for (int blob = 0; blob < blobs; ++blob)
        {
            double wide = random.NextDouble() * 6.0 + 3.0;
            double tall = random.NextDouble() * 4.0 + 2.0;
            double length = random.NextDouble() * 6.0 + 3.0;
            double centerX = random.NextDouble() * (Width - wide - 2.0) + 1.0 + wide / 2.0;
            double centerY = random.NextDouble() * (Height - tall - 4.0) + 2.0 + tall / 2.0;
            double centerZ = random.NextDouble() * (Width - length - 2.0) + 1.0 + length / 2.0;
            for (int i = 0; i < basin.Length; ++i)
            {
                int x = i / Height / Width;
                int y = i % Height;
                int z = i / Height % Width;
                if (x is 0 or Width - 1 || y is 0 or Height - 1 || z is 0 or Width - 1)
                    continue;
                double byX = (x - centerX) / (wide / 2.0);
                double byY = (y - centerY) / (tall / 2.0);
                double byZ = (z - centerZ) / (length / 2.0);
                if (byX * byX + byY * byY + byZ * byZ < 1.0)
                    basin[i] = true;
            }
        }

        return basin;
    }

    private bool CanHold(Level level, BlockPos corner, bool[] basin)
    {
        for (int i = 0; i < basin.Length; ++i)
        {
            if (!IsEdge(basin, i))
                continue;
            BlockState state = level.GetBlockState(At(corner, i));
            Material material = state.GetMaterial();
            if (i % Height >= Waterline ? material.IsLiquid() : !material.IsSolid() && state != _fluid)
                return false;
        }

        return true;
    }

    private void LineBank(Level level, Random random, BlockPos corner, bool[] basin)
    {
        for (int i = 0; i < basin.Length; ++i)
        {
            if (!IsEdge(basin, i) || i % Height >= Waterline && random.NextInt(2) == 0)
                continue;
            BlockPos pos = At(corner, i);
            BlockState state = level.GetBlockState(pos);
            if (state.GetMaterial().IsSolid() && !s_kept.Contains(state.GetBlock()))
                ForestEdits.Set(level, pos, _bank);
        }
    }

    private static bool IsEdge(bool[] basin, int i)
    {
        int x = i / Height / Width;
        int y = i % Height;
        int z = i / Height % Width;
        return !basin[i] && (x < Width - 1 && basin[i + Width * Height] || x > 0 && basin[i - Width * Height] ||
                             z < Width - 1 && basin[i + Height] || z > 0 && basin[i - Height] ||
                             y < Height - 1 && basin[i + 1] || y > 0 && basin[i - 1]);
    }

    private static BlockPos At(BlockPos corner, int i)
    {
        return corner.Offset(i / Height / Width, i % Height, i / Height % Width);
    }
}
