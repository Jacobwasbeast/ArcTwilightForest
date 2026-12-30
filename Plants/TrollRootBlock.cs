using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Plants;

public class TrollRootBlock : HangingPlantBlock
{
    private static readonly Tag<Block> s_stones =
        TagRegistry.Block(new Identifier("minecraft:base_stone_overworld"));

    internal TrollRootBlock() : base(AABB.NewPermanent(0.1, 0.0, 0.1, 0.9, 1.0, 0.9))
    {
    }

    protected override bool CanHangFrom(BlockState above)
    {
        return above.GetBlock() is TrollRootBlock || s_stones.Contains(above.GetBlock());
    }
}
