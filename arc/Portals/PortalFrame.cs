using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Plants;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Portals;

internal static class PortalFrame
{
    private const int First = -1;
    private const int Last = 2;
    private const int Clearance = 5;

    private static readonly Tag<Block> s_decoration =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":portal/generated_decoration"));

    internal static void Build(Level level, BlockPos corner)
    {
        BlockState grass = GameBlocks.GrassBlock.DefaultBlockState;
        BlockState dirt = GameBlocks.Dirt.DefaultBlockState;
        for (int x = First; x <= Last; ++x)
        {
            for (int z = First; z <= Last; ++z)
            {
                BlockPos pos = corner.Offset(x, 0, z);
                if (IsFrame(x, z))
                    level.SetBlockAndUpdate(pos, grass);
                else if (!ForestPlantBlock.HasSolidTop(level, pos.Below()))
                    level.SetBlockAndUpdate(pos.Below(), dirt);
                for (int y = 1; y <= Clearance; ++y)
                    level.RemoveBlock(pos.Above(y));
            }
        }

        BlockState portal = TwilightPortals.Portal.DefaultBlockState;
        List<Block> decorations = s_decoration.Values();
        for (int x = First; x <= Last; ++x)
        {
            for (int z = First; z <= Last; ++z)
            {
                bool frame = IsFrame(x, z);
                BlockState state = frame
                    ? decorations[level.Random.NextInt(decorations.Count)].DefaultBlockState
                    : portal;
                level.SetBlock(corner.Offset(x, frame ? 1 : 0, z), state, Block.UpdateClients, false);
            }
        }
    }

    private static bool IsFrame(int x, int z) => x is First or Last || z is First or Last;
}
