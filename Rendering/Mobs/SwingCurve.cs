namespace ArcTwilightForest.Rendering.Mobs;

internal readonly struct SwingCurve
{
    private const float RockedBack = 10.0f;
    private const float Released = 30.0f;
    private const float Landed = 33.0f;
    private const float Recovering = 50.0f;
    private const float Finished = 60.0f;

    private readonly float _back;
    private readonly float _forward;

    internal SwingCurve(float back, float forward)
    {
        _back = back;
        _forward = forward;
    }

    internal float Get(float time)
    {
        return time switch
        {
            <= RockedBack => _back * time / RockedBack,
            <= Released => _back,
            <= Landed => _back + (_forward - _back) * (time - Released) / (Landed - Released),
            <= Recovering => _forward,
            <= Finished => _forward * (Finished - time) / (Finished - Recovering),
            _ => 0.0f
        };
    }
}
