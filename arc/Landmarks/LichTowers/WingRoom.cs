using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class WingRoom : TowerPart
{
    private const int ShaftHeight = 5;

    private static readonly string[] s_ladders = { "", "02", "0134", "1245" };

    private readonly HashSet<BlockPos> _hangings;

    internal WingRoom(JoinedTemplate join, RoomPlan plan, Random random)
        : base(join, PartRole.Indoors, TowerMasonry.Room)
    {
        Size = plan.Size;
        IsOnGround = plan.IsOnGround;
        Ladder = plan.CanClimb ? FindLadder(join, plan.Size) : -1;
        _hangings = ChooseHangings(join.Spot, random);
    }

    internal int Size { get; }
    internal bool IsOnGround { get; }
    internal int Ladder { get; }
    internal bool HasLadderUp => Ladder >= 0;
    internal bool HasLadderDown => Join.Source.Front == Direction.Down;

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        if (HasLadderDown)
            OpenHatch(canvas, Join.Source);
        if (HasLadderUp)
            RaiseLadder(canvas, Join.Spare[Ladder]);
        if (!IsOnGround)
            return;
        SetCorner(canvas, Box.X0, Box.Z0);
        SetCorner(canvas, Box.X1, Box.Z0);
        SetCorner(canvas, Box.X0, Box.Z1);
        SetCorner(canvas, Box.X1, Box.Z1);
    }

    protected override void Furnish(PieceCanvas canvas, string marker, BlockPos pos)
    {
        if (!RoomFurnisher.IsHanging(marker) || _hangings.Contains(pos))
            RoomFurnisher.Furnish(canvas, marker, pos, Rotation);
    }

    private static int FindLadder(JoinedTemplate join, int size)
    {
        for (int i = 0; i < join.Spare.Count; ++i)
        {
            string target = join.Spare[i].Target;
            if (target.StartsWith(TowerJoints.Ladder, StringComparison.Ordinal) &&
                s_ladders[size].Contains(target[^1]))
                return i;
        }

        return -1;
    }

    private static HashSet<BlockPos> ChooseHangings(TemplateSpot spot, Random random)
    {
        var places = new List<BlockPos>();
        foreach (TemplateMarker marker in spot.FindMarkers(spot.Box))
        {
            if (RoomFurnisher.IsHanging(marker.Name))
                places.Add(marker.Pos);
        }

        Mth.Shuffle(places, random);
        var chosen = new HashSet<BlockPos>();
        var columns = new HashSet<int>();
        var rows = new HashSet<int>();
        foreach (BlockPos place in places)
        {
            if (columns.Contains(place.X) || rows.Contains(place.Z))
                continue;
            columns.Add(place.X);
            rows.Add(place.Z);
            chosen.Add(place);
        }

        return chosen;
    }

    private static void OpenHatch(PieceCanvas canvas, TemplateJoint hatch)
    {
        BlockState ladder = GameBlocks.Ladder.DefaultBlockState.SetValue(LadderBlock.Facing, hatch.Top);
        for (int y = -1; y <= 1; ++y)
            canvas.Put(ladder, hatch.Pos.Above(y));
        for (int y = 2; y <= ShaftHeight; ++y)
            canvas.Put(GameBlocks.Air.DefaultBlockState, hatch.Pos.Above(y));
    }

    private void RaiseLadder(PieceCanvas canvas, TemplateJoint foot)
    {
        BlockState ladder = GameBlocks.Ladder.DefaultBlockState.SetValue(LadderBlock.Facing, foot.Top);
        for (int y = foot.Pos.Y; y < Box.Y1; ++y)
            canvas.Put(ladder, new BlockPos(foot.Pos.X, y, foot.Pos.Z));
        canvas.Put(GameBlocks.Cobblestone.DefaultBlockState, new BlockPos(foot.Pos.X, Box.Y1, foot.Pos.Z));
    }

    private void SetCorner(PieceCanvas canvas, int x, int z)
    {
        canvas.Put(GameBlocks.StoneBricks.DefaultBlockState, new BlockPos(x, Box.Y0, z));
        canvas.Put(GameBlocks.StoneBricks.DefaultBlockState, new BlockPos(x, Box.Y0 + 1, z));
    }
}
