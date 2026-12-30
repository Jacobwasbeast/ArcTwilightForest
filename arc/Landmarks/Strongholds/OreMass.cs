using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class OreMass
{
    private const int Low = 4;
    private const int Width = 10;
    private const int Bottom = 8;
    private const int Height = 15;
    private const int Drips = 400;
    private const int DripLength = 3;
    private const int OreTries = 10;
    private const float Middle = 8.5f;
    private const float MiddleHeight = 18.0f;
    private const float Radius = 5.5f;
    private const float Roughness = 3.5f;

    private readonly BlockState[,,] _blocks = new BlockState[Width, Height, Width];
    private readonly Random _random;

    internal OreMass(Random random)
    {
        _random = random;
        BlockState stone = GameBlocks.Stone.DefaultBlockState;
        for (int x = 0; x < Width; ++x)
        for (int z = 0; z < Width; ++z)
        for (int y = 0; y < Height; ++y)
        {
            float distance = Math.Abs(x + Low - Middle) + Math.Abs(z + Low - Middle) +
                             Math.Abs(y + Bottom - MiddleHeight);
            if (distance < Radius + (random.NextFloat() - random.NextFloat()) * Roughness)
                _blocks[x, y, z] = stone;
        }

        for (int i = 0; i < Drips; ++i)
        {
            if (!FindBlock(out int x, out int y, out int z))
                continue;
            for (int drop = 0; drop < DripLength; ++drop)
                _blocks[x, y - drop, z] = stone;
        }

        AddOre(GameBlocks.RedstoneOre, 8);
        AddOre(GameBlocks.IronOre, 8);
        AddOre(GameBlocks.GoldOre, 6);
        AddOre(GameBlocks.Glowstone, 2);
        AddOre(GameBlocks.EmeraldOre, 2);
        AddOre(GameBlocks.DiamondOre, 4);
    }

    internal void Build(PieceCanvas canvas)
    {
        for (int x = 0; x < Width; ++x)
        for (int z = 0; z < Width; ++z)
        for (int y = 0; y < Height; ++y)
        {
            if (_blocks[x, y, z] != null)
                canvas.Set(_blocks[x, y, z], x + Low, y + Bottom, z + Low);
        }
    }

    private void AddOre(Block ore, int count)
    {
        for (int i = 0; i < count; ++i)
        for (int j = 0; j < OreTries; ++j)
        {
            if (!FindBlock(out int x, out int y, out int z))
                continue;
            _blocks[x, y, z] = ore.DefaultBlockState;
            break;
        }
    }

    private bool FindBlock(out int x, out int y, out int z)
    {
        x = 1 + _random.NextInt(Width - 1);
        z = 1 + _random.NextInt(Width - 1);
        y = DripLength - 1 + _random.NextInt(Height - DripLength + 1);
        return _blocks[x, y, z] != null;
    }
}
