using System;
using System.Collections.Generic;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Mazes;

internal readonly record struct MazeRoom(int X, int Z)
{
    internal static void Pick(List<MazeRoom> rooms, int cells, int gap, Random random)
    {
        MazeRoom room;
        do
            room = new MazeRoom(random.NextInt(cells - 2) + 1, random.NextInt(cells - 2) + 1);
        while (room.IsCrowded(rooms, gap));
        rooms.Add(room);
    }

    private bool IsCrowded(List<MazeRoom> rooms, int gap)
    {
        if (X == 1 && Z == 1)
            return true;
        foreach (MazeRoom room in rooms)
        {
            if (Math.Abs(X - room.X) < gap && Math.Abs(Z - room.Z) < gap)
                return true;
        }

        return false;
    }
}
