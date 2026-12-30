using System;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class TemplatePool
{
    private readonly string[] _names;
    private readonly int[] _weights;
    private readonly int _total;

    internal TemplatePool(string[] names, int[] weights)
    {
        _names = names;
        _weights = weights;
        foreach (int weight in weights)
            _total += weight;
    }

    internal string Pick(Random random)
    {
        int roll = random.NextInt(_total);
        for (int i = 0; i < _names.Length - 1; ++i)
        {
            roll -= _weights[i];
            if (roll < 0)
                return _names[i];
        }

        return _names[^1];
    }

    internal string[] Shuffle(Random random)
    {
        var names = new string[_names.Length];
        var order = new double[names.Length];
        for (int i = 0; i < order.Length; ++i)
        {
            double delay = -Math.Log(1.0 - random.NextDouble()) / _weights[i];
            int at = i;
            for (; at > 0 && order[at - 1] > delay; --at)
            {
                order[at] = order[at - 1];
                names[at] = names[at - 1];
            }

            order[at] = delay;
            names[at] = _names[i];
        }

        return names;
    }
}
