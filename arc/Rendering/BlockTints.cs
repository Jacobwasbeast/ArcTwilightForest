using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering;

internal static class BlockTints
{
    internal static void Register(int color, params Block[] blocks)
    {
        Register((view, pos) => color, () => color, blocks);
    }

    internal static void Register(Func<LevelSource, BlockPos, int> placed, Func<int> carried, params Block[] blocks)
    {
        ColorProviderRegistry.Block.Register(
            (state, view, pos, index) => view == null || pos == null ? carried() : placed(view, pos.Value), blocks);
        foreach (Block block in blocks)
        {
            Item item = Item.ByBlock(block);
            if (item != Items.Air)
                ColorProviderRegistry.Item.Register((stack, index) => carried(), item);
        }

        ClientLifecycleEvents.ClientStarted.Register(client =>
        {
            foreach (Block block in blocks)
                client.BlockColors.RegisterStateColor(state => carried(), block);
        });
    }
}
