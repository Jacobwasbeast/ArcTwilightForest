using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Threads;

internal static class TwilightThreads
{
    internal static Block RedThread { get; private set; }
    internal static BlockEntityType<RedThreadEntity> ThreadType { get; private set; }

    internal static void Register()
    {
        var thread = new RedThreadBlock();
        RedThread = BuildingBlocks.Add("red_thread", thread, new RedThreadItem(thread),
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly());
        ThreadType = TwilightRegistry.AddType("red_thread", () => new RedThreadEntity(), RedThread);
    }
}
