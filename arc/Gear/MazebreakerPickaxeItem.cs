using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

public sealed class MazebreakerPickaxeItem : ForestPickaxeItem
{
    private const float MazeSpeed = 16.0f;

    private static readonly Tag<Block> s_mazeStone =
        TagRegistry.Block(new Identifier(TwilightForestMod.Id + ":mazebreaker_accelerated_mining"));

    internal MazebreakerPickaxeItem(GearTraits traits) : base(GearMetal.Diamond, traits)
    {
    }

    public override float GetDestroySpeed(ItemInstance itemInstance, BlockState state)
    {
        float speed = base.GetDestroySpeed(itemInstance, state);
        return IsMazeStone(state) ? speed * MazeSpeed : speed;
    }

    internal static bool IsMazeStone(BlockState state) => s_mazeStone.Contains(state.GetBlock());
}
