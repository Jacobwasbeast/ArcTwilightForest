using System;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class FenceWalker
{
    private const int FullLength = 7;
    private const int TurnAt = 4;
    private const int MostPieces = 16;
    private const int LongestEnd = 32;
    private const int Overlap = 2;
    private const int ClimbDistance = 20;
    private const int ClimbMargin = 2;

    private readonly FencePlanner _planner;
    private readonly Random _random;
    private readonly string _side;
    private readonly Rotation _turn;
    private readonly BoundingBox _goal;

    internal FenceWalker(FencePlanner planner, Random random, string side, Rotation turn, BoundingBox goal)
    {
        _planner = planner;
        _random = random;
        _side = side;
        _turn = turn;
        _goal = goal;
    }

    internal void Walk(PerimeterFence front)
    {
        PerimeterFence fence = GoAround(Extend(front, Rotation.None, FullLength));
        if (fence == null || !fence.Join.TryFind(_side, out TemplateJoint end))
            return;
        BlockPos near = Clamp(end.Pos);
        int gap = Math.Max(Math.Max(Math.Abs(near.X - end.Pos.X), Math.Abs(near.Y - end.Pos.Y)),
            Math.Abs(near.Z - end.Pos.Z));
        int distance = Math.Min(gap + 1, LongestEnd);
        Rotation turn = _turn;
        while (distance > Overlap && fence != null)
        {
            int length = Math.Min(distance, FullLength);
            distance -= length;
            fence = Extend(fence, turn, length);
            turn = Rotation.None;
        }
    }

    private PerimeterFence GoAround(PerimeterFence fence)
    {
        int turnAt = TurnAt;
        int foldAt = _random.NextInt(TurnAt - 1);
        int folded = 0;
        int unfolded = 0;
        bool startsFold = false;
        for (int i = 0; i < MostPieces && fence != null; ++i)
        {
            if (!fence.Join.TryFind(_side, out TemplateJoint end))
                return fence;
            bool isTurning = i == turnAt;
            if (i > turnAt)
            {
                if (IsLevelWithGoal(end))
                    return fence;
            }
            else if (i == foldAt)
            {
                folded = 1 + _random.NextInt(i + 1);
                unfolded = turnAt - folded;
                turnAt += folded;
                startsFold = true;
            }

            Rotation turn = isTurning ? _turn : Rotation.None;
            if (folded > 0)
            {
                turn = startsFold ? _turn : Rotation.None;
                startsFold = --folded == 0;
            }
            else if (unfolded > 0)
            {
                if (startsFold)
                    turn = Rotation.Clockwise180.GetRotated(_turn);
                startsFold = false;
                --unfolded;
            }

            fence = Extend(fence, turn, FullLength);
        }

        return fence;
    }

    private bool IsLevelWithGoal(TemplateJoint end)
    {
        BlockPos near = Clamp(end.Pos);
        Direction inward = _turn.Rotate(end.Top);
        return (near.X - end.Pos.X) * inward.StepX + (near.Z - end.Pos.Z) * inward.StepZ == 0;
    }

    private PerimeterFence Extend(PerimeterFence fence, Rotation turn, int length)
    {
        if (fence == null || !fence.Join.TryFind(_side, out TemplateJoint end))
            return null;
        BlockPos near = Clamp(end.Pos);
        int climb = 0;
        if (Math.Abs(near.X - end.Pos.X) + Math.Abs(near.Z - end.Pos.Z) <= ClimbDistance)
        {
            int height = fence.Box.Y0;
            int goal = Math.Min(Math.Max(height - 1, _goal.Y0 + ClimbMargin), _goal.Y1 - ClimbMargin) - 1;
            climb = Math.Sign(goal - height);
        }

        return _planner.Add(length, end.Pos.Above(climb - 1), end.Front.GetOpposite(), turn.Rotate(end.Top),
            end.Target);
    }

    private BlockPos Clamp(BlockPos pos) => new(Math.Min(Math.Max(pos.X, _goal.X0), _goal.X1),
        Math.Min(Math.Max(pos.Y, _goal.Y0), _goal.Y1), Math.Min(Math.Max(pos.Z, _goal.Z0), _goal.Z1));
}
