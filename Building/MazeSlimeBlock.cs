using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Building;

public sealed class MazeSlimeBlock : SlimeBlock
{
    private static readonly Tag<Block> s_mazestone =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":mazestone"));

    internal MazeSlimeBlock()
    {
    }

    internal static bool Grips(Block block) => block is MazeSlimeBlock || s_mazestone.Contains(block);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;
}
