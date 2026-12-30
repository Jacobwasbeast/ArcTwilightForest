using System;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Landmarks.Templates;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Mobs.Monsters.Rising;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Features;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Terrain.Ruins;

internal sealed class Graveyard : Feature
{
    private const string Folder = "feature/graveyard/";
    private const float LostShare = 0.2f;
    private const int WebOdds = 12;
    private const int SpawnerOdds = 4;
    private const int TrapOdds = 3;
    private const int Columns = 4;
    private const int Rows = 5;
    private const int Aisle = 2;
    private const int ColumnStep = 5;
    private const int RowStep = 2;
    private const int Surface = 2;
    private const int Reach = 31;

    private static readonly string[] s_graves = { "grave_full", "grave_upper", "grave_lower" };

    internal Graveyard() : base(false)
    {
    }

    public override bool Place(Level level, Random random, BlockPos origin)
    {
        ForestTemplate yard = ForestTemplates.Get(Folder + "graveyard");
        Rotation rotation = Rotation.GetRandom(random);
        Mirror mirror = Mirror.Values[random.NextInt(Mirror.Values.Length + 1) % Mirror.Values.Length];
        BoundingBox frame = new TemplateSpot(yard, default, rotation, mirror).Box;
        var size = new BlockPos(frame.GetXSpan(), frame.GetYSpan(), frame.GetZSpan());
        int left = (origin.X - 8 & -16) + 8;
        int front = (origin.Z - 8 & -16) + 8;
        if (!RuinGround.TryLevel(level, left, front, size, true, out int floor))
            return false;
        var clip = new BoundingBox(left - 8, 1, front - 8, left - 8 + Reach, Level.MaxBuildHeight - 1,
            front - 8 + Reach);
        var canvas = new PieceCanvas(level, clip, random);
        var corner = new BlockPos(left - frame.X0, floor - 1 - frame.Y0, front - frame.Z0);
        var spot = new TemplateSpot(yard, corner, rotation, mirror);
        spot.Place(canvas, new BlockChange[] { new MissingBlocks(LostShare, GameBlocks.GrassBlock) });
        SpreadWebs(canvas, spot, yard.Size);
        for (int i = 0; i < Columns * Rows; ++i)
        {
            if (i / Columns != Rows / 2)
                Dig(canvas, spot, new BlockPos(Aisle + i % Columns * ColumnStep, 0, Aisle + i / Columns * RowStep));
        }

        return true;
    }

    private static void SpreadWebs(PieceCanvas canvas, TemplateSpot spot, BlockPos size)
    {
        for (int x = 1; x < size.X - 1; ++x)
        {
            for (int z = 1; z < size.Z - 1; ++z)
            {
                BlockPos pos = spot.Find(new BlockPos(x, Surface, z));
                if (canvas.Level.IsEmptyBlock(pos) && canvas.Random.NextInt(WebOdds) == 0)
                    canvas.Put(GameBlocks.Cobweb.DefaultBlockState, pos);
            }
        }
    }

    private static void Dig(PieceCanvas canvas, TemplateSpot yard, BlockPos place)
    {
        Random random = canvas.Random;
        int kind = random.NextInt(s_graves.Length);
        TemplateSpot grave = yard.Join(ForestTemplates.Get(Folder + s_graves[kind]), yard.Find(place));
        grave.Place(canvas, Array.Empty<BlockChange>());
        foreach (TemplateMarker marker in grave.FindMarkers(canvas.Clip))
        {
            canvas.Put(GameBlocks.Air.DefaultBlockState, marker.Pos);
            if (random.NextInt(SpawnerOdds) == 0)
                canvas.SetSpawner(GraveMonsters.RisingZombie.GameType, marker.Pos);
        }

        if (kind != 0 || random.NextBoolean())
            return;
        if (random.NextInt(TrapOdds) == 0)
        {
            yard.Join(ForestTemplates.Get(Folder + "grave_trap"), yard.Find(place.Offset(-1, 0, -1)))
                .Place(canvas, Array.Empty<BlockChange>());
        }

        BlockPos chest = yard.Find(place.Offset(random.NextInt(2), 1, 0));
        canvas.PlaceChest("graveyard", yard.Turn(Direction.West), chest, true);
        canvas.Put(GameBlocks.MossyCobblestone.DefaultBlockState, chest.Below());
        canvas.PlaceMob(TwilightMonsters.Wraith.GameType, chest.Above(Surface));
    }
}
