using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Woods;

public sealed class TimberBlock : RotatedPillarBlockImpl
{
    private readonly MaterialColor _bark;

    internal TimberBlock(MaterialColor heart, MaterialColor bark) : base(Material.Wood, heart) => _bark = bark;

    public override MaterialColor GetMapColor(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetAxis(state) == DirectionAxis.Y ? MaterialColor : _bark;
    }
}
