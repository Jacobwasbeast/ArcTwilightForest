using ConsolesForever.Client.Particles;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class LeafRuneParticle : Particle
{
    private const int FirstRune = 225;
    private const int RuneCount = 26;
    private const float LargestSize = 2.5f;
    private const int ShortestLife = 40;
    private const int ExtraLife = 10;
    private const float LeastWeight = 0.15f;
    private const float ExtraWeight = 0.1f;
    private const float DarkestShade = 0.4f;
    private const float ExtraShade = 0.6f;
    private const float Tint = 0.9f;

    internal LeafRuneParticle(Level level, double x, double y, double z) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        Xd = 0.0;
        Yd = 0.0;
        Zd = 0.0;
        Size = Random.NextFloat() * LargestSize;
        Lifetime = ShortestLife + Random.NextInt(ExtraLife);
        Gravity = LeastWeight + Random.NextFloat() * ExtraWeight;
        float shade = Random.NextFloat() * ExtraShade + DarkestShade;
        SetColor(Tint * shade, Tint * shade, shade);
        SetMiscTex(FirstRune + Random.NextInt(RuneCount));
    }

    public override ulong GetType() => ParticleKind.Particle;
}
