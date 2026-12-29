using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Woods;

public sealed class RootBlock : Block
{
    private const int FewestSticks = 3;
    private const int ExtraSticks = 3;

    internal RootBlock() : base(Material.Wood)
    {
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => GameItems.Stick;

    public override int GetResourceCount(Random random) => FewestSticks + random.NextInt(ExtraSticks);
}
