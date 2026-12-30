using ConsolesForever.Core;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class BellTower : MazeTower
{
    private const int Floors = 8;
    private const int Length = 21;
    private const int WindowHeight = 14;
    private const int UpperWindows = 48;
    private const int LowerWindows = 24;

    private static readonly TowerFloors s_floors = new(Floors, 1);

    internal BellTower(int depth, BlockPos pos, Direction facing)
        : base(depth, Stretch(pos, facing, -Radius, -TowerFloors.Rise, -Length / 2, Length - 1 - Radius,
            s_floors.Height - TowerFloors.Rise, Length / 2), facing, CastleColour.Blue, s_floors)
    {
    }

    internal override void Dress(LandmarkLayout layout)
    {
        layout.Add(new BellFooting(Depth, Box, Facing));
        layout.Add(new CrenellatedRoof(Depth, Box, Facing));
        CastleFilling.Add(layout, "bell_tower", "room", Locate(0, TowerFloors.Rise + 1, Length / 2),
            Facing.GetCounterClockWise(), Direction.UP);
    }

    internal override void Build(PieceCanvas canvas)
    {
        base.Build(canvas);
        foreach (Rotation rotation in Rotation.Values)
        {
            PieceCanvas side = canvas.Turn(rotation);
            for (int x = 5; x < Length - 4; x += 2)
                BuildWindow(side, x, UpperWindows);
            for (int x = 1; x < Length - 1; x += 8)
            {
                BuildWindow(side, x, LowerWindows);
                BuildWindow(side, x + 2, LowerWindows);
            }
        }
    }

    protected override void BuildFloors(PieceCanvas canvas)
    {
    }

    private void BuildWindow(PieceCanvas side, int x, int y) =>
        side.Fill(Colour.Field, x, y, 0, x, y + WindowHeight, 0);
}
