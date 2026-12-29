using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class SortingParticle : FadingParticle
{
    private const float Fall = 1.2f;

    private readonly double _endX;
    private readonly double _endY;
    private readonly double _endZ;
    private readonly double _pathX;
    private readonly double _pathY;
    private readonly double _pathZ;

    internal SortingParticle(Level level, double x, double y, double z, double pathX, double pathY, double pathZ,
        SortingLook look, TextureAtlasSprite sprite) : base(level, x + pathX, y + pathY, z + pathZ, sprite)
    {
        _endX = x;
        _endY = y;
        _endZ = z;
        _pathX = pathX;
        _pathY = pathY;
        _pathZ = pathZ;
        Size = look.Size * (Random.NextFloat() * 0.3f + 0.2f);
        Lifetime = Random.NextInt(look.ExtraLife) + look.ShortestLife;
        SetColor(look.Red, look.Green, look.Blue);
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
