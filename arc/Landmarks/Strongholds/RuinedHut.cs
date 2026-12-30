using System;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Trophies;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class RuinedHut : StrongholdPiece
{
    internal RuinedHut(BlockPos corner) : base(2, Frame(corner, Direction.South, 0, 0, 9, 5, 9), Direction.South)
    {
    }

    internal override bool IsGuarded => false;

    internal override BeardKind Beard => BeardKind.None;
    internal override int SpawnList => -1;

    internal override void Grow(StrongholdGrowth growth)
    {
        growth.ExtendRuins(this, Rotation.None, 4, 1, 9);
        growth.ExtendRuins(this, Rotation.Clockwise90, -1, 1, 4);
        growth.ExtendRuins(this, Rotation.Clockwise180, 4, 1, -1);
        growth.ExtendRuins(this, Rotation.Counterclockwise90, 9, 1, 4);
    }

    internal override void Build(PieceCanvas canvas)
    {
        BuildWalls(canvas);
        StrongholdWalls.OpenRuinDoor(canvas, 4, 1, 8, false);
        StrongholdWalls.OpenRuinDoor(canvas, 0, 1, 4, true);
        StrongholdWalls.OpenRuinDoor(canvas, 4, 1, 0, false);
        StrongholdWalls.OpenRuinDoor(canvas, 8, 1, 4, true);
        canvas.Fill(StrongholdBlocks.Pillar, 2, -2, 2, 6, 0, 6);
        canvas.Clear(3, -2, 3, 5, 2, 5);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.East), 2, 0, 3, 2, 0, 6);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.West), 6, 0, 2, 6, 0, 6);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.South), 3, 0, 2, 5, 0, 2);
        canvas.Fill(StrongholdBlocks.MakeStair(Direction.North), 3, 0, 6, 5, 0, 6);
        canvas.Set(TwilightTrophies.Pedestal.DefaultBlockState, 2, 1, 2);
        canvas.Fill(StrongholdBlocks.Shield, 2, -1, 2, 6, -1, 6);
    }

    private static void BuildWalls(PieceCanvas canvas)
    {
        BoundingBox part = canvas.Reach;
        for (int y = 0; y <= 4; ++y)
        for (int x = Math.Max(0, part.X0); x <= Math.Min(8, part.X1); ++x)
        for (int z = Math.Max(0, part.Z0); z <= Math.Min(8, part.Z1); ++z)
        {
            if (canvas.Get(x, y, z).GetMaterial() == Material.Air)
                continue;
            bool isWall = y == 0 || y == 4 || x == 0 || x == 8 || z == 0 || z == 8;
            canvas.Set(isWall ? StrongholdBlocks.PickWall(canvas.Random) : GameBlocks.Air.DefaultBlockState, x, y, z);
        }
    }
}
