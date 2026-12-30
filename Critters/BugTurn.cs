using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Critters;

internal sealed class BugTurn
{
    private const int ShortestRest = 200;
    private const int ExtraRest = 200;
    private const int WidestTurn = 15;

    private int _rest;
    private int _goal;

    internal int Degrees { get; private set; }

    internal void Tick(Random random)
    {
        if (_rest > 0)
        {
            --_rest;
            return;
        }

        if (Degrees == 0 && _goal == 0)
        {
            _rest = ShortestRest + random.NextInt(ExtraRest);
            _goal = random.NextInt(WidestTurn) - random.NextInt(WidestTurn);
        }

        if (Degrees < _goal)
            ++Degrees;
        else if (Degrees > _goal)
            --Degrees;
        if (Degrees == _goal)
            _goal = 0;
    }
}
