using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal static class CastleDungeon
{
    private const int Flights = 3;
    private const int UpperSpread = 2;
    private const int LowerSpread = 3;

    internal static void Lay(LandmarkLayout layout, BlockPos top)
    {
        var steps = new DungeonSteps(0, top, Direction.South);
        layout.Add(steps);
        for (int i = 0; i < Flights; ++i)
        {
            steps = steps.TurnBack();
            layout.Add(steps);
        }

        steps = new DungeonLevel(layout, UpperSpread).Lay(steps);
        if (steps != null)
            steps = new DungeonLevel(layout, LowerSpread).Lay(steps);
        if (steps != null)
            layout.Add(new ForgeRoom(steps.FindBelow(ForgeRoom.Drop), steps.Facing));
    }
}
