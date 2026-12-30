using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Terrain.Ruins;

internal sealed class FancyWell : ForestWell
{
    internal FancyWell() : base("fancy_well")
    {
    }

    protected override void Furnish(PieceCanvas canvas, TemplateSpot spot, string marker, BlockPos pos) =>
        canvas.PlaceContainer(GameBlocks.Barrel.DefaultBlockState.SetValue(BarrelBlock.Facing(), Direction.UP),
            "fancy_well", pos);
}
