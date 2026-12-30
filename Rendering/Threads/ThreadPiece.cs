using Arc.Api.Client.Models;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Threads;

internal readonly record struct ThreadPiece(float Left, float Right, float Bottom, float Top, float U, float V)
{
    private const float Middle = 8.0f;
    private const float Gap = 0.2f;

    private static readonly ThreadPiece s_up = new(-1.0f, 1.0f, 1.0f, 8.0f, 9.0f, 2.0f);
    private static readonly ThreadPiece s_down = new(-1.0f, 1.0f, -8.0f, -1.0f, 13.0f, 2.0f);
    private static readonly ThreadPiece s_left = new(-8.0f, -1.0f, -1.0f, 1.0f, 9.0f, 10.0f);
    private static readonly ThreadPiece s_right = new(1.0f, 8.0f, -1.0f, 1.0f, 9.0f, 14.0f);

    internal const int Corners = 4;

    internal static ThreadPiece Centre { get; } = new(-1.0f, 1.0f, -1.0f, 1.0f, 4.0f, 0.0f);

    internal static ThreadPiece Find(Direction face, Direction arm)
    {
        if (arm == GetUp(face))
            return s_up;
        if (arm == GetRight(face))
            return s_right;
        return arm == GetRight(face).GetOpposite() ? s_left : s_down;
    }

    internal ModelVertex GetCorner(Direction face, int corner)
    {
        Direction up = GetUp(face);
        Direction right = GetRight(face);
        float across = corner is 1 or 2 ? Right : Left;
        float along = corner >= 2 ? Top : Bottom;
        return new ModelVertex(
            Middle + face.StepX * (Middle - Gap) + right.StepX * across + up.StepX * along,
            Middle + face.StepY * (Middle - Gap) + right.StepY * across + up.StepY * along,
            Middle + face.StepZ * (Middle - Gap) + right.StepZ * across + up.StepZ * along,
            U + across - Left, V + along - Bottom);
    }

    private static Direction GetUp(Direction face)
    {
        if (face == Direction.North)
            return Direction.UP;
        return face == Direction.South ? Direction.Down : Direction.North;
    }

    private static Direction GetRight(Direction face)
    {
        if (face == Direction.UP)
            return Direction.West;
        if (face == Direction.West)
            return Direction.Down;
        return face == Direction.East ? Direction.UP : Direction.East;
    }
}
