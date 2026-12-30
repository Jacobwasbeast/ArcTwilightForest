using System;
using ConsolesForever.Blocks;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal static class TowerDamage
{
    private const int Fires = 3;
    private const int Corners = 8;

    internal static void Strike(PieceCanvas canvas, Random random, int x, int y, int z, int strength)
    {
        int radius = random.NextInt(strength) + strength;
        Clear(canvas, x, y, z, radius);
        for (int i = 0; i < Fires; ++i)
        {
            int fireX = x + PickSide(random, radius - 1);
            int fireY = y + PickSide(random, radius - 1);
            int fireZ = z + PickSide(random, radius - 1);
            Burn(canvas, new Random(random.NextLong()), fireX, fireY, fireZ, radius - 1);
            Clear(canvas, fireX, fireY, fireZ, radius - 2);
        }
    }

    private static int PickSide(Random random, int reach) => random.NextBoolean() ? reach : -reach;

    private static void Clear(PieceCanvas canvas, int x, int y, int z, int radius)
    {
        for (int stepX = -radius; stepX <= radius; ++stepX)
        for (int stepY = -radius; stepY <= radius; ++stepY)
        for (int stepZ = -radius; stepZ <= radius; ++stepZ)
        {
            if (IsInBlob(Math.Abs(stepX), Math.Abs(stepY), Math.Abs(stepZ), radius))
                canvas.Set(TowerBlocks.Air, x + stepX, y + stepY, z + stepZ);
        }
    }

    private static void Burn(PieceCanvas canvas, Random random, int x, int y, int z, int radius)
    {
        for (int stepX = 0; stepX <= radius; ++stepX)
        for (int stepY = 0; stepY <= radius; ++stepY)
        for (int stepZ = 0; stepZ <= radius; ++stepZ)
        {
            if (!IsInBlob(stepX, stepY, stepZ, radius))
                continue;
            for (int corner = 0; corner < Corners; ++corner)
                BurnBlock(canvas, random, x + ((corner & 1) == 0 ? stepX : -stepX),
                    y + ((corner & 4) == 0 ? stepY : -stepY), z + ((corner & 2) == 0 ? stepZ : -stepZ));
        }
    }

    private static void BurnBlock(PieceCanvas canvas, Random random, int x, int y, int z)
    {
        if (canvas.Get(x, y, z).GetMaterial() == Material.Air)
            return;
        canvas.Set(GameBlocks.Netherrack.DefaultBlockState, x, y, z);
        if (canvas.Get(x, y + 1, z).GetMaterial() == Material.Air && random.NextBoolean())
            canvas.Set(GameBlocks.Fire.DefaultBlockState, x, y + 1, z);
    }

    private static bool IsInBlob(int x, int y, int z, int radius)
    {
        int longest = Math.Max(x, Math.Max(y, z));
        int shortest = Math.Min(x, Math.Min(y, z));
        int middle = x + y + z - longest - shortest;
        return longest + (int)(middle * 0.5 + shortest * 0.25) <= radius;
    }
}
