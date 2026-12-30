using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal static class CaveWalls
{
    internal const string Loot = "troll_garden";

    private const int Margin = 5;
    private const int Spread = 7;
    private const int Drift = 4;
    private const int ObsidianRarity = 8;
    private const int VeinRarity = 4;
    private const int ThickRarity = 3;
    private const int ShortestMonolith = 7;
    private const int MonolithRange = 8;

    internal static void Build(PieceCanvas canvas, Random random, int size, int height)
    {
        if (random.NextBoolean())
        {
            BuildBrackets(canvas, random, size, height);
        }
        else if (random.NextBoolean())
        {
            BuildRocks(canvas, random, size, height);
            BuildRocks(canvas, random, size, height);
        }
    }

    internal static void BuildCrate(PieceCanvas canvas, int size)
    {
        int middle = size / 2;
        BlockState obsidian = GameBlocks.Obsidian.DefaultBlockState;
        canvas.Fill(obsidian, middle - 2, 0, middle - 2, middle + 1, 3, middle + 1);
        canvas.Clear(middle - 1, 1, middle - 1, middle, 2, middle);
        canvas.SetChest(Loot, middle, 1, middle);
    }

    internal static void BuildMonolith(PieceCanvas canvas, Random random, int size)
    {
        int middle = size / 2;
        int height = ShortestMonolith + random.NextInt(MonolithRange);
        PieceCanvas turned = canvas.Turn(Rotation.Values[random.NextInt(Rotation.Values.Length)]);
        BlockState obsidian = GameBlocks.Obsidian.DefaultBlockState;
        turned.Fill(obsidian, middle - 1, 0, middle - 1, middle - 1, height, middle - 1);
        turned.Fill(obsidian, middle, 0, middle - 1, middle, height - 2, middle - 1);
        turned.Fill(obsidian, middle - 1, 0, middle, middle - 1, height - 2, middle);
        turned.Fill(obsidian, middle, 0, middle, middle, height - 4, middle);
    }

    private static void BuildBrackets(PieceCanvas canvas, Random random, int size, int height)
    {
        int z = Margin + random.NextInt(Spread);
        for (int y = 1 + random.NextInt(4); y < height; y += 2)
        {
            int width = 1 + random.NextInt(2) + random.NextInt(2);
            int depth = 1 + random.NextInt(2) + random.NextInt(2);
            CaveMushrooms.BuildBracket(canvas, CaveMushrooms.PickCap(random), size - 1, y, z, width, depth);
            z = Move(random, z, size);
        }
    }

    private static void BuildRocks(PieceCanvas canvas, Random random, int size, int height)
    {
        int z = Margin + random.NextInt(Spread);
        for (int y = 1 + random.NextInt(2); y < height; y += 2)
        {
            int depth = random.NextInt(ThickRarity) == 0 ? 2 : 1;
            canvas.Fill(PickRock(random), size - 1 - depth, y - 1, z - 1, size - 1, y + 1, z + 1);
            z = Move(random, z, size);
        }
    }

    private static BlockState PickRock(Random random)
    {
        if (random.NextInt(ObsidianRarity) == 0)
            return GameBlocks.Obsidian.DefaultBlockState;
        Block rock = random.NextInt(VeinRarity) == 0 ? TwilightMasonry.Trollsteinn : GameBlocks.Stone;
        return rock.DefaultBlockState;
    }

    private static int Move(Random random, int z, int size)
    {
        z += random.NextInt(Drift) - random.NextInt(Drift);
        return z < Margin || z > size - Margin ? Margin + random.NextInt(Spread) : z;
    }
}
