using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.TrollCaves;

internal sealed class TrollGarden : TrollCavern
{
    internal const int Width = 30;

    private const int DirtPatches = 24;
    private const int MyceliumPatches = 16;
    private const int UberousPatches = 16;
    private const int Glooms = 8;
    private const int Mushrooms = 16;

    private bool? _isAtHome;

    internal TrollGarden(int depth, BlockPos corner, Direction facing)
        : base(depth, Frame(corner, facing, Width, TunnelHeight), facing, Width, TunnelHeight)
    {
    }

    internal override void Build(PieceCanvas canvas)
    {
        _isAtHome ??= IsInHighlands((TwilightBiomeSource)canvas.Level.Dimension.BiomeSource);
        if (_isAtHome == false)
            return;
        Hollow(canvas);
        CaveWalls.BuildCrate(canvas, Size);
        Random random = MakeRandom(canvas.Level);
        for (int i = 0; i < DirtPatches; ++i)
            Scatter(canvas, CaveSoils.Dirt, random, PickSpot(random));
        for (int i = 0; i < MyceliumPatches; ++i)
            Scatter(canvas, CaveSoils.Mycelium, random, PickSpot(random));
        for (int i = 0; i < UberousPatches; ++i)
        {
            BlockPos spot = PickSpot(random);
            Scatter(canvas, CaveSoils.Uberous, random, spot);
            ScatterAbove(canvas, CaveSoils.Uberous, random, spot);
        }

        for (int i = 0; i < Glooms; ++i)
            GrowMushroom(canvas, CaveMushrooms.Gloom, random);
        for (int i = 0; i < Mushrooms; ++i)
            GrowMushroom(canvas, random.NextBoolean() ? CaveMushrooms.Brown : CaveMushrooms.Red, random);
        GrowSpikes(canvas);
    }

    private void GrowMushroom(PieceCanvas canvas, Feature mushroom, Random random)
    {
        BlockPos spot = PickSpot(random);
        canvas.Set(GameBlocks.Mycelium.DefaultBlockState, spot.X, 0, spot.Z);
        Scatter(canvas, mushroom, random, spot.Above());
    }

    private bool IsInHighlands(TwilightBiomeSource biomes)
    {
        for (int x = Box.X0 - 1; x <= Box.X1 + 1; ++x)
        for (int z = Box.Z0 - 1; z <= Box.Z1 + 1; ++z)
        {
            if (biomes.GetKind(x, z) != ForestBiome.Highlands)
                return false;
        }

        return true;
    }
}
