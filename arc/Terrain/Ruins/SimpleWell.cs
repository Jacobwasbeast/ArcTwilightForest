using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal sealed class SimpleWell : ForestWell
{
    internal SimpleWell() : base("simple_well")
    {
    }

    protected override int Lift => 1;

    protected override void Furnish(PieceCanvas canvas, TemplateSpot spot, string marker, BlockPos pos)
    {
        Random random = canvas.Random;
        if (random.NextBoolean())
        {
            Block wall = random.NextBoolean() ? GameBlocks.Cobblestone : GameBlocks.MossyCobblestone;
            canvas.Put(wall.DefaultBlockState, pos);
            return;
        }

        Direction side = spot.Turn(ReadSide(marker[^1]));
        canvas.PlaceContainer(GameBlocks.Barrel.DefaultBlockState.SetValue(BarrelBlock.Facing(), side), "well", pos);
        if (random.NextBoolean())
            return;
        canvas.Put(GameBlocks.Hopper.DefaultBlockState.SetValue(HopperBlock.Facing, side.GetOpposite()),
            pos.Relative(side));
    }
}
