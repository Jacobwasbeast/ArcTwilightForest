using ArcTwilightForest.Terrain.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ArcTwilightForest.Mobs.Animals;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Features;

internal sealed class MonolithFeature : Feature
{
    private const int Shortest = 10;
    private const int Heights = 10;
    private const int Ravens = 2;
    private const int RavenReach = 8;

    private static readonly float[] s_parts = { 1.0f, 0.75f, 0.75f, 0.5f };
    private static readonly int[] s_order = { 0, 1, 2, 3, 3, 0, 1, 2, 2, 3, 0, 1, 1, 2, 3, 0 };

    internal MonolithFeature() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        int height = Shortest + random.NextInt(Heights);
        int turn = random.NextInt(4);
        if (!ForestSurface.IsClear(level, origin, 2, height, 2, false))
            return false;
        for (int pillar = 0; pillar < 4; ++pillar)
        {
            int top = (int)(height * s_parts[s_order[turn * 4 + pillar]]);
            for (int y = 0; y <= top; ++y)
            {
                Block block = y == height ? GameBlocks.LapisBlock : GameBlocks.Obsidian;
                ForestEdits.Set(level, origin.Offset(pillar % 2, y - 1, pillar / 2), block.DefaultBlockState);
            }
        }

        for (int i = 0; i < Ravens; ++i)
        {
            SettleRaven(level, random, origin.X + random.NextInt(RavenReach) - random.NextInt(RavenReach),
                origin.Z + random.NextInt(RavenReach) - random.NextInt(RavenReach));
        }

        return true;
    }

    private static void SettleRaven(Level level, Random random, int x, int z)
    {
        if (!level.HasChunkAt(new BlockPos(x, 0, z)))
            return;
        BlockPos pos = ForestSurface.FindFloor(level, x, z);
        Entity raven = EntityIO.NewEntity(TwilightAnimals.Raven.GameType, level);
        raven.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, random.NextFloat() * 360.0f, 0.0f);
        level.AddEntity(raven);
    }
}
