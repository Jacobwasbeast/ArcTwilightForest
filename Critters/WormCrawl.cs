using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Critters;

internal sealed class WormCrawl
{
    private const int Unset = -1;
    private const int FullTurn = 360;
    private const int RightAngle = 90;
    private const int Sides = 4;
    private const int ShortestRest = 200;
    private const int ExtraRest = 200;

    private int _degrees = Unset;
    private int _goal;
    private int _rest;

    internal int Degrees => Math.Max(_degrees, 0);

    internal float GetLift(int segment, float partialTicks)
    {
        return _rest > 0 ? 0.0f : Math.Min(0.0f, MathF.Sin((_goal - _degrees - partialTicks) / 2.0f + segment));
    }

    internal void Tick(Random random)
    {
        if (_degrees == Unset)
            _degrees = random.NextInt(Sides) * RightAngle;
        if (_rest > 0)
        {
            --_rest;
            return;
        }

        if (_goal == 0)
        {
            _rest = ShortestRest + random.NextInt(ExtraRest);
            _goal = random.NextInt(Sides) * RightAngle;
        }

        if (++_degrees > FullTurn)
            _degrees = 0;
        if (_degrees == _goal)
            _goal = 0;
    }
}
