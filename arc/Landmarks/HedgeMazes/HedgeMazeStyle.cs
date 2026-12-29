using System.Collections.Generic;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Landmarks.Mazes;
using ArcTwilightForest.Landmarks.Shaping;
using ConsolesForever.Blocks.States;

namespace ArcTwilightForest.Landmarks.HedgeMazes;

internal sealed class HedgeMazeStyle : LandmarkStyle
{
    private const int GroundReach = 24;
    private const int GroundLines = 4;
    private const int PitPadding = 4;
    private const int ChunkEnd = 15;

    private readonly MazeLook _look;

    internal HedgeMazeStyle()
    {
        BlockState hedge = TwilightRegistry.FindBlock("hedge").DefaultBlockState;
        _look = new MazeLook
        {
            CorridorWidth = 2, Tall = 3, RootDepth = 3, Wall = _ => hedge,
            Root = TwilightRegistry.FindBlock("mazestone").DefaultBlockState,
            Torch = TwilightCritters.Firefly.DefaultBlockState, TorchChance = 0.75f, Post = new HedgePost()
        };
    }

    internal override int Reach => 3;
    internal override int Margin => GroundMargin;
    internal override LandmarkClearance Clearance => new(2, LandUse.Surface);

    internal override void AddShapes(LandmarkPlan plan, List<TerrainShape> shapes) =>
        shapes.Add(new PyramidPit(plan.Bounds, PitPadding));

    protected override void Lay(LandmarkLayout layout) => 
        layout.Add(new HedgeMazePiece(layout.Start, layout.Random, _look));

    protected override int FindHeight(GroundLevels ground, int x, int z)
    {
        int chunkX = x & ~ChunkEnd;
        int chunkZ = z & ~ChunkEnd;
        return ground.GetAverage(chunkX - GroundReach, chunkZ - GroundReach, chunkX + ChunkEnd + GroundReach,
            chunkZ + ChunkEnd + GroundReach, GroundLines);
    }
}
