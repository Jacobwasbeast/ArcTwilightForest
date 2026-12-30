using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class DungeonLevel
{
    private const int ExitTries = 8;
    private const int RoomTries = 12;

    private readonly LandmarkLayout _layout;
    private readonly int _spread;
    private DungeonSteps _exit;

    internal DungeonLevel(LandmarkLayout layout, int spread)
    {
        _layout = layout;
        _spread = spread;
    }

    internal DungeonSteps Lay(DungeonSteps stairs)
    {
        var entrance = new DungeonEntrance(stairs.FindBelow(DungeonSteps.RoomDrop), stairs.Facing);
        _layout.Add(entrance);
        Extend(entrance);
        return _exit;
    }

    private void Extend(DungeonRoom room)
    {
        bool isEnd = room.Depth == _spread;
        int tries = isEnd ? ExitTries : RoomTries;
        Rotation turn = Rotation.GetRandom(_layout.Random);
        for (int i = 0; i < tries && !(isEnd && _exit != null); ++i)
        {
            turn = turn.GetRotated(Rotation.Values[i & 3]);
            BlockPos pos = room.FindNext(_layout.Random, turn);
            Direction facing = turn.Rotate(Direction.South);
            if (isEnd)
                AddExit(room, pos, facing);
            else if (new DungeonRoom(room.Depth + 1, pos, facing) is var next && TryAdd(next, room))
                Extend(next);
        }
    }

    private void AddExit(DungeonRoom room, BlockPos pos, Direction facing)
    {
        var exit = new DungeonExit(room.Depth + 1, pos, facing);
        if (!TryAdd(exit, room))
            return;
        _exit = exit.MakeStairs(room);
        _layout.Add(_exit);
    }

    private bool TryAdd(DungeonRoom room, DungeonRoom from)
    {
        if (_layout.FindCollision(room.Box, from) != null || !room.IsUnderPlateau(_layout.Ground))
            return false;
        _layout.Add(room);
        return true;
    }
}
