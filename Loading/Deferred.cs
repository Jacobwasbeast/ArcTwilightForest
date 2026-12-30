using System;

namespace ArcTwilightForest.Loading;

internal sealed class Deferred<T> where T : class
{
    private readonly object _lock = new();
    private readonly Func<T> _make;
    private volatile T _value;

    internal Deferred(Func<T> make) => _make = make;

    internal T Value
    {
        get
        {
            if (_value != null)
                return _value;
            lock (_lock)
                return _value ??= _make();
        }
    }
}
