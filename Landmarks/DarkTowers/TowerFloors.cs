using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.DarkTowers;

internal sealed class TowerFloors
{
    internal const int Spacing = 5;

    private const int TimberFloors = 4;
    private const int BossDrop = 2;
    private const int StrikeRise = 4;

    private readonly PieceCanvas _canvas;
    private readonly Random _random;
    private readonly int _size;
    private readonly int _height;
    private readonly int _ground;
    private readonly bool _hasBoss;

    internal TowerFloors(PieceCanvas canvas, Random random, int size, int height, int ground, bool hasBoss)
    {
        _canvas = canvas;
        _random = random;
        _size = size;
        _height = height;
        _ground = ground;
        _hasBoss = hasBoss;
    }

    internal void Build()
    {
        int floors = _height / Spacing;
        bool hasTimber = _random.NextBoolean();
        int outer = (floors - (hasTimber ? TimberFloors : floors / 2)) / 2;
        int bottom = outer * Spacing;
        int top = _height - bottom - 1;
        BuildStack(0, bottom);
        BuildStack(top, _height - 1);
        if (_hasBoss)
            BuildBossTop();
        if (hasTimber)
            TimberMaze.Build(_canvas, _random, _size, bottom, top, FindTurn(top + 1));
        else
            BuilderShaft.Build(_canvas, _random, _size, bottom, top, FindTurn(top + 1));
    }

    private Rotation FindTurn(int y) => Rotation.Values[(_ground + y) % Rotation.Values.Length];

    private void BuildStack(int bottom, int top)
    {
        Rotation turn = FindTurn(bottom);
        int start = bottom;
        if (bottom == 0)
        {
            BuildStairs(_canvas.Turn(turn), 0);
            turn = turn.GetRotated(Rotation.Counterclockwise90);
            BuildHall(_canvas.Turn(turn));
            start = Spacing;
        }

        for (int y = start; y < top; y += Spacing)
        {
            bool isFirst = y == bottom;
            bool isLast = y >= top - Spacing;
            bool isHighest = y >= _height - Spacing - BossDrop;
            PieceCanvas floor = _canvas.Turn(turn);
            BuildFloor(floor, y, isFirst, isHighest);
            if (!isLast)
                BuildStairs(floor, y);
            if (_hasBoss && bottom > 0)
            {
                if (!isLast)
                    Laboratory.Build(floor, y, y < _height - Laboratory.ReactorClearance);
            }
            else if (!isLast || isHighest)
                TowerRooms.Furnish(floor, _random, y, _ground + y, isFirst, isLast);
            turn = turn.GetRotated(Rotation.Counterclockwise90);
        }
    }

    private void BuildBossTop()
    {
        int y = _height + StrikeRise;
        TowerDamage.Strike(_canvas, _random, 12, y, 3, 4);
        TowerDamage.Strike(_canvas, _random, 3, y, 12, 4);
        TowerDamage.Strike(_canvas, _random, 3, y, 3, 4);
        TowerDamage.Strike(_canvas, _random, 12, y, 12, 4);
        TowerDamage.Strike(_canvas, _random, 8, y, 8, 5);
        _canvas.Set(TwilightBosses.UrGhast.Spawner.DefaultBlockState, 9, _height - BossDrop, 9);
    }

    private void BuildFloor(PieceCanvas canvas, int y, bool isFirst, bool isHighest)
    {
        int half = _size / 2;
        int last = _size - 2;
        int front = isFirst ? 1 : 3;
        canvas.Fill(TowerBlocks.Towerwood, half + 1, y, 1, last, y, half + 1);
        canvas.Fill(TowerBlocks.Towerwood, 1, y, half + 1, last, y, last);
        canvas.Fill(TowerBlocks.Encased, 1, y, half, half, y, half);
        canvas.Fill(TowerBlocks.Encased, half, y, front, half, y, half);
        canvas.Fill(TowerBlocks.Fence, 1, y + 1, half, half, y + 1, half);
        canvas.Fill(TowerBlocks.Fence, half, y + 1, front, half, y + 1, half);
        if (!isHighest)
            return;
        canvas.Fill(TowerBlocks.Encased, 1, y, half - 2, 3, y, half);
        canvas.Fill(TowerBlocks.Fence, 1, y + 1, half - 2, 3, y + 1, half);
        canvas.Fill(TowerBlocks.Fence, 1, y, half - 1, 2, y, half);
        canvas.Clear(1, y + 1, half - 1, 2, y + 1, half);
    }

    private void BuildStairs(PieceCanvas canvas, int y)
    {
        BlockState stair = TowerBlocks.MakeStair(Direction.South);
        for (int step = 0; step < Spacing; ++step)
        {
            int z = _size / 2 + 4 - step;
            int stepY = y + step + 1;
            canvas.Fill(stair, 1, stepY, z, 2, stepY, z);
            canvas.Fill(TowerBlocks.Towerwood, 1, stepY, z - 1, 3, stepY, z - 1);
            if (step == 0)
                canvas.Set(TowerBlocks.MakeStair(Direction.East), 3, stepY, z);
            else if (step < Spacing - 1)
            {
                canvas.Set(TowerBlocks.Encased, 3, stepY, z);
                canvas.Fill(TowerBlocks.Fence, 3, stepY + 1, z, 3, stepY + 2, z);
            }
        }
    }

    private static void BuildHall(PieceCanvas canvas)
    {
        TowerFurniture.BuildFirePit(canvas, 13, 1, 3);
        TowerFurniture.BuildFirePit(canvas, 3, 1, 13);
        TowerFurniture.BuildFirePit(canvas, 13, 1, 13);
        TowerFurniture.BuildFrame(canvas, 7, 0, 7, 3, 4, 3, false);
    }
}
