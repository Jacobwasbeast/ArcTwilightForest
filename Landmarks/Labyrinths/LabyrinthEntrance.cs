using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Labyrinths;

internal sealed class LabyrinthEntrance : LandmarkPiece
{
    private const int Shift = 14;
    private const int Width = 35;
    private const int Height = 12;
    private const int HutShift = 10;
    private const int HutSize = 15;
    private const int HutHeight = 4;
    private const int SoilRadius = 16;
    private const float SoilSteepness = 0.8f;
    private const float RoofChance = 0.7f;
    private const float RubbleChance = 0.2f;

    private readonly BoundingBox _hut;

    internal LabyrinthEntrance(BlockPos middle, Random random)
        : base(new BoundingBox(middle.X - Shift, middle.Y, middle.Z - Shift, middle.X - Shift + Width,
            middle.Y + Height, middle.Z - Shift + Width), Direction.From2DDataValue(random.NextInt(4)))
    {
        _hut = new BoundingBox(Box.X0 + HutShift, Box.Y0, Box.Z0 + HutShift, Box.X0 + HutShift + HutSize,
            Box.Y0 + HutHeight, Box.Z0 + HutShift + HutSize);
    }

    internal override void Build(PieceCanvas canvas)
    {
        BlockPos center = _hut.GetCenter();
        SoilDome.Cover(canvas, new BlockPos(center.X, _hut.Y0 - 1, center.Z), SoilRadius, SoilSteepness,
            block => block == GameBlocks.Stone, GameBlocks.Dirt.DefaultBlockState);
        BuildHut(canvas.Within(_hut, Facing));
    }

    private static void BuildHut(PieceCanvas canvas)
    {
        BlockState air = GameBlocks.Air.DefaultBlockState;
        canvas.Shell(LabyrinthBlocks.Plain, air, 0, 5, 0, HutSize, 5, HutSize, true, RoofChance);
        canvas.Fill(LabyrinthBlocks.Mosaic, 0, 0, 0, HutSize, 0, HutSize);
        canvas.Cover(LabyrinthBlocks.Decorative, 0, 1, 0, HutSize, 1, HutSize);
        canvas.Cover(LabyrinthBlocks.Brick, 0, 2, 0, HutSize, 3, HutSize);
        canvas.Cover(LabyrinthBlocks.Decorative, 0, 4, 0, HutSize, 4, HutSize);
        canvas.Shell(GameBlocks.Gravel.DefaultBlockState, air, 0, 0, 0, HutSize, 5, HutSize, true, RubbleChance);
        canvas.Fill(LabyrinthBlocks.Fence, 6, 1, 0, 9, 4, 0);
        canvas.Clear(7, 1, 0, 8, 3, 0);
        canvas.Fill(LabyrinthBlocks.Fence, 6, 1, HutSize, 9, 4, HutSize);
        canvas.Clear(7, 1, HutSize, 8, 3, HutSize);
        canvas.Fill(LabyrinthBlocks.Fence, 0, 1, 6, 0, 4, 9);
        canvas.Clear(0, 1, 7, 0, 3, 8);
        canvas.Fill(LabyrinthBlocks.Fence, HutSize, 1, 6, HutSize, 4, 9);
        canvas.Clear(HutSize, 1, 7, HutSize, 3, 8);
        canvas.Clear(1, 1, 1, HutSize - 1, HutHeight, HutSize - 1);
        canvas.Fill(LabyrinthBlocks.Decorative, 5, 1, 5, 10, 1, 10);
        canvas.Fill(LabyrinthBlocks.Decorative, 5, 4, 5, 10, 4, 10);
        canvas.Shell(LabyrinthBlocks.Bars, air, 5, 2, 5, 10, 3, 10, false, RoofChance);
        canvas.Clear(6, 0, 6, 9, HutHeight, 9);
    }
}
