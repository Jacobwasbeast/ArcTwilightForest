using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Critters;

internal sealed class FireflyGlow
{
    private const float Step = 0.05f;
    private const int LongestRest = 50;

    private bool _isRising;
    private int _rest;

    internal float Strength { get; private set; }

    internal void Tick(Random random)
    {
        if (_rest > 0)
        {
            --_rest;
            return;
        }

        if (_isRising && Strength >= 1.0f)
            _isRising = false;
        if (_isRising)
            Strength += Step;
        else if (Strength > 0.0f)
            Strength = Math.Max(0.0f, Strength - Step);
        if (_isRising || Strength > 0.0f)
            return;
        _isRising = true;
        _rest = random.NextInt(LongestRest);
    }
}
