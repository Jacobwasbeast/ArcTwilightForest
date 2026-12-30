using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Mobs.Animals;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.QuestGroves;

internal sealed class QuestGrove : TemplatePiece
{
    private const string Template = "quest_grove";
    private const string RamMarker = "quest_ram";
    private const string DropperMarker = "dispenser";
    private const string Loot = "quest_grove_dropper";
    private const int FloorDepth = 2;
    private const float RuinChance = 0.5f;

    internal QuestGrove(BlockPos corner) : this(new TemplateSpot(ForestTemplates.Get(Template), corner))
    {
    }

    private QuestGrove(TemplateSpot spot) : base(Raise(spot.Box), new TemplateLayer(spot,
        new CrumblingBlock(RuinChance, GameBlocks.MossyStoneBricks), AgedMasonry.StoneBricks))
    {
    }

    internal override BeardKind Beard => BeardKind.Thin;

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        if (marker == RamMarker)
            canvas.PlaceMob(TwilightAnimals.QuestRam.GameType, pos);
        else if (marker == DropperMarker)
            canvas.PlaceContainer(GameBlocks.Dropper.DefaultBlockState
                .SetValue(DispenserBlock.Facing, Direction.North), Loot, pos);
    }

    private static BoundingBox Raise(BoundingBox box)
    {
        var raised = new BoundingBox(box);
        raised.Move(0, FloorDepth, 0);
        return raised;
    }
}
