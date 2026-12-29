using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Animals;

internal struct FlapState
{
    private const float Rise = 1.2f;
    private const float Fall = 0.3f;
    private const float Slowing = 0.9f;
    private const float Beat = 2.0f;

    private float _length;
    private float _lastLength;
    private float _strength;
    private float _lastStrength;
    private float _speed;

    internal void Tick(bool isOnGround)
    {
        _lastLength = _length;
        _lastStrength = _strength;
        _strength = Mth.Clamp(_strength + (isOnGround ? -Fall : Rise), 0.0f, 1.0f);
        if (!isOnGround && _speed < 1.0f)
            _speed = 1.0f;
        _speed *= Slowing;
        _length += _speed * Beat;
    }

    internal readonly float GetLength(float partialTicks) => _lastLength + (_length - _lastLength) * partialTicks;

    internal readonly float GetStrength(float partialTicks) =>
        _lastStrength + (_strength - _lastStrength) * partialTicks;
}
