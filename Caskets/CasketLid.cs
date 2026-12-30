using System;

namespace ArcTwilightForest.Caskets;

internal sealed class CasketLid
{
    private const float Speed = 0.1f;

    private bool _isOpen;
    private float _start;
    private long _time;

    internal void Move(bool isOpen, long time)
    {
        if (isOpen == _isOpen)
            return;
        _start = GetOpenness(time);
        _time = time;
        _isOpen = isOpen;
    }

    internal float GetOpenness(float time)
    {
        float moved = Math.Max(0.0f, time - _time) * Speed;
        return Math.Clamp(_isOpen ? _start + moved : _start - moved, 0.0f, 1.0f);
    }
}
