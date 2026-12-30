using System;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Strongholds;

internal sealed class StrongholdGrowth
{
    private const int DeepestRoom = 30;
    private const int RoomRange = 75;
    private const int DeepestRuin = 100;
    private const int RuinRange = 48;

    private readonly LandmarkLayout _layout;
    private readonly BoundingBox _entrance;
    private readonly RoomDeck _deck;

    internal StrongholdGrowth(LandmarkLayout layout, BoundingBox entrance)
    {
        _layout = layout;
        _entrance = entrance;
        _deck = new RoomDeck(layout);
    }

    internal Random Random => _layout.Random;

    internal void StartWing(StrongholdPiece from, Rotation turn, int x, int y, int z)
    {
        _deck.Refill();
        Extend(from, turn, x, y, z);
    }

    internal void Extend(StrongholdPiece from, Rotation turn, int x, int y, int z)
    {
        BlockPos entry = from.Locate(x, y, z);
        if (from.Depth >= DeepestRoom || !IsInRange(entry, RoomRange))
            return;
        if (!BreakIn(entry))
        {
            StrongholdPiece room = _deck.Draw(from.Depth + 1, turn.Rotate(from.Facing), entry);
            if (room == null)
                return;
            Add(room);
        }

        from.AddDoorBefore(turn, x, y, z);
    }

    internal void ExtendRuins(StrongholdPiece from, Rotation turn, int x, int y, int z)
    {
        BlockPos entry = from.Locate(x, y, z);
        if (from.Depth >= DeepestRuin || !IsInRange(entry, RuinRange))
            return;
        int depth = from.Depth + 1;
        Direction facing = turn.Rotate(from.Facing);
        StrongholdPiece ruin = Random.NextInt(5) switch
        {
            1 => new RuinedPassage(depth, facing, entry, RuinExits.Left),
            2 => new RuinedPassage(depth, facing, entry, RuinExits.Right),
            3 => new RuinedPassage(depth, facing, entry, RuinExits.Ahead),
            4 => new RuinedStairs(depth, facing, entry),
            _ => new RuinedPassage(depth, facing, entry, RuinExits.Left | RuinExits.Right)
        };
        if (_layout.FindCollision(ruin.Box) == null)
            Add(ruin);
    }

    internal void Add(StrongholdPiece piece)
    {
        _layout.Add(piece);
        piece.Grow(this);
    }

    private bool BreakIn(BlockPos entry)
    {
        foreach (LandmarkPiece piece in _layout.Pieces)
        {
            if (piece.Box.IsInside(entry))
                return ((StrongholdPiece)piece).BreakIn(entry);
        }

        return false;
    }

    private bool IsInRange(BlockPos entry, int range) =>
        Math.Abs(entry.X - _entrance.X0) <= range && Math.Abs(entry.Z - _entrance.Z0) <= range;
}
