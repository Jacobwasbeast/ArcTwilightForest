using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class CourtyardPiece : TemplatePiece
{
    private const string Folder = "courtyard/";
    private const string Overgrown = "_big";
    private const string Decayed = "_decayed";
    private const int TerraceDepth = 3;
    private const float LooseLeaves = 0.5f;
    private const float WallHoles = 0.05f;
    private const float WallsLeftWhole = 0.9f;

    private CourtyardPiece(BoundingBox box, BeardKind beard, int groundDelta, params TemplateLayer[] layers)
        : base(box, layers)
    {
        Beard = beard;
        GroundDelta = groundDelta;
    }

    internal override BeardKind Beard { get; }
    internal override int GroundDelta { get; }

    internal static CourtyardPiece MakePath(BlockPos corner)
    {
        TemplateSpot spot = Find("pathway", corner);
        var box = new BoundingBox(spot.Box);
        box.Move(0, 1, 0);
        return new CourtyardPiece(box, BeardKind.Thin, 0, new TemplateLayer(spot, AgedMasonry.Nagastone));
    }

    internal static CourtyardPiece MakeWall(string name, BlockPos corner, Rotation rotation)
    {
        TemplateSpot spot = Find(name, corner, rotation);
        return new CourtyardPiece(spot.Box, BeardKind.Thin, 0, new TemplateLayer(spot, new CrumblingBlock(WallHoles),
                AgedMasonry.SmoothStone, AgedMasonry.Nagastone, AgedMasonry.StoneBricks, AgedMasonry.Cobblestone),
            new TemplateLayer(Find(name + Decayed, corner, rotation), new CrumblingBlock(WallsLeftWhole),
                AgedMasonry.Cobblestone));
    }

    internal static CourtyardPiece MakeHedge(string name, BlockPos corner, Rotation rotation)
    {
        BlockPos size = ForestTemplates.Get(Folder + name).Size;
        bool isSideways = rotation == Rotation.Clockwise90 || rotation == Rotation.Counterclockwise90;
        int width = isSideways ? size.Z : size.X;
        int depth = isSideways ? size.X : size.Z;
        bool isPushedEast = rotation == Rotation.Clockwise90 || rotation == Rotation.Clockwise180;
        bool isPushedSouth = rotation == Rotation.Clockwise180 || rotation == Rotation.Counterclockwise90;
        BlockPos turned = corner.Offset(isPushedEast ? depth - 1 : 0, 0, isPushedSouth ? width - 1 : 0);
        TemplateSpot spot = Find(name, turned, rotation);
        return new CourtyardPiece(spot.Box, BeardKind.Thin, 0, new TemplateLayer(spot, AgedMasonry.Nagastone),
            new TemplateLayer(Find(name + Overgrown, turned, rotation), WithoutAir.Rule,
                new CrumblingBlock(LooseLeaves)));
    }

    internal static CourtyardPiece MakeTerrace(string name, BlockPos corner)
    {
        TemplateSpot spot = Find(name, corner);
        return new CourtyardPiece(spot.Box, BeardKind.Box, TerraceDepth, LayTerrace(spot));
    }

    internal static CourtyardPiece MakeHedgeTerrace(BlockPos corner)
    {
        const string name = "terrace_hedge";
        TemplateSpot spot = Find(name, corner);
        return new CourtyardPiece(spot.Box, BeardKind.Box, TerraceDepth, LayTerrace(spot),
            new TemplateLayer(Find(name + Overgrown, corner), WithoutAir.Rule, new CrumblingBlock(LooseLeaves)));
    }

    private static TemplateLayer LayTerrace(TemplateSpot spot) =>
        new(spot, TerraceEdge.Rule, AgedMasonry.Nagastone, AgedMasonry.StoneBricks);

    private static TemplateSpot Find(string name, BlockPos corner, Rotation rotation = null) =>
        new(ForestTemplates.Get(Folder + name), corner, rotation);
}
