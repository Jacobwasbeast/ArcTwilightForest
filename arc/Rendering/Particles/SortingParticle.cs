using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SortingParticle : FadingParticle
{
    private const int ShortestLife = 19;
    private const int ExtraLife = 10;
    private const float Fall = 1.2f;

    private readonly double _endX;
    private readonly double _endY;
    private readonly double _endZ;
    private readonly double _pathX;
    private readonly double _pathY;
    private readonly double _pathZ;

    internal SortingParticle(Level level, double x, double y, double z, double pathX, double pathY, double pathZ,
        TextureAtlasSprite sprite) : base(level, x + pathX, y + pathY, z + pathZ, sprite)
    {
        _endX = x;
        _endY = y;
        _endZ = z;
        _pathX = pathX;
        _pathY = pathY;
        _pathZ = pathZ;
        Size = 4.0f * (Random.NextFloat() * 0.3f + 0.2f);
        Lifetime = Random.NextInt(ExtraLife) + ShortestLife;
        SetColor(0.0f, 0.9f, 0.1f);
    }

    public override void Move(double xa, double ya, double za)
    {
        float left = 1.0f - (float)Age / Lifetime;
        float done = 1.0f - left;
        X = _endX + _pathX * left;
        Y = _endY + _pathY * left - done * done * done * done * Fall;
        Z = _endZ + _pathZ * left;
    }
}
