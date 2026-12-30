using ArcTwilightForest.Jars;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Racks;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Camps;

internal sealed class CampPlot : TemplatePiece
{
    private const char Turned = '@';
    private const string Seat = "twilight_oak_slab";
    private const string FoodRack = "birch_drying_rack";
    private const string ArmourRack = "canopy_drying_rack";
    private const string Pot = "tent_pot";
    private const string Picture = "painting";
    private const int SeatOdds = 4;
    private const int TurnsPerSide = 4;

    internal CampPlot(JoinedTemplate plot, int sink, Random random)
        : base(plot.Spot.Box, new TemplateLayer(plot.Spot, CampColours.Pick(plot.Name, random))) => GroundDelta = sink;

    internal override BeardKind Beard => BeardKind.Box;
    internal override int GroundDelta { get; }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        int split = marker.IndexOf(Turned);
        string kind = split < 0 ? marker : marker[..split];
        Direction side = split < 0 ? Direction.South : Direction.ByName(marker[(split + 1)..]);
        Direction facing = Turn(side);
        switch (kind)
        {
            case Seat:
                PutSeat(canvas, pos);
                break;
            case FoodRack:
                PutRack(canvas, FoodRack, "camp_drying_rack", facing, pos);
                break;
            case "camp_armor_rack":
                PutRack(canvas, ArmourRack, "camp_armor_rack", facing, pos);
                break;
            case Pot:
                PutJar(canvas, facing, pos);
                break;
            case Picture:
                WallPaintings.Hang(canvas, pos, facing, 1, 1, 1);
                break;
        }
    }

    private static void PutSeat(PieceCanvas canvas, BlockPos pos)
    {
        bool isTaken = canvas.Random.NextInt(SeatOdds) == 0;
        canvas.Put(isTaken
            ? TwilightRegistry.FindBlock(Seat).DefaultBlockState
            : GameBlocks.Air.DefaultBlockState, pos);
    }

    private static void PutRack(PieceCanvas canvas, string rack, string loot, Direction facing, BlockPos pos)
    {
        canvas.Put(TwilightRegistry.FindBlock(rack).DefaultBlockState.SetValue(DryingRackBlock.Facing, facing), pos);
        if (canvas.Level.GetBlockEntity(pos) is DryingRackBlockEntity hung)
            hung.SetItem(0, LootPicks.PickFirst(canvas.Level, loot, canvas.Random));
    }

    private static void PutJar(PieceCanvas canvas, Direction facing, BlockPos pos)
    {
        canvas.Put(TwilightJars.MasonJar.DefaultBlockState, pos);
        if (canvas.Level.GetBlockEntity(pos) is MasonJarBlockEntity jar)
            jar.Fill(LootPicks.PickFirst(canvas.Level, "camp_pot", canvas.Random), facing.Data2D * TurnsPerSide);
    }
}
