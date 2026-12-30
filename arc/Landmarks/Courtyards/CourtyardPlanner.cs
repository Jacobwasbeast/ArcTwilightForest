using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.Courtyards;

internal sealed class CourtyardPlanner
{
    private const int Radius = 44;

    private readonly LandmarkLayout _layout;
    private readonly BlockPos _center;
    private readonly CourtyardMaze _maze;

    internal CourtyardPlanner(LandmarkLayout layout)
    {
        _layout = layout;
        _center = layout.Start.Offset(1, 0, 1);
        _maze = new CourtyardMaze(layout.Random);
    }

    internal void Lay()
    {
        _layout.Add(new NagaCourtyard(_center));
        BlockPos corner = _center.Offset(-Radius, 0, -Radius);
        new CourtyardGarden(_layout, _maze, corner).Lay();
        new CourtyardWalls(_layout, _maze, corner, _center.Offset(Radius, 0, Radius)).Lay();
    }
}
