namespace ArcTwilightForest.Frost;

internal sealed class ColdBuildUp
{
    private const int FrozenTicks = 140;
    private const int ThawPerTick = 2;

    private int _ticks;
    private int _last;

    internal bool IsFrozen => _ticks == FrozenTicks;

    internal void Add(int amount, int now)
    {
        int thawed = System.Math.Max(0, now - _last - 1) * ThawPerTick;
        _ticks = System.Math.Min(FrozenTicks, System.Math.Max(0, _ticks - thawed) + amount);
        _last = now;
    }
}
