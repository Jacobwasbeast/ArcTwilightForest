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
        RedThread = TwilightRegistry.AddBlock("red_thread", thread,
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly());
        TwilightRegistry.AddItem("red_thread", new RedThreadItem(thread), TwilightShelves.Items);
        ThreadType = TwilightRegistry.AddType("red_thread", () => new RedThreadEntity(), RedThread);
    }
}
