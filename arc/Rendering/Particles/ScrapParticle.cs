using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class ScrapParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int FullBright = 0xF000F0;
    private const float ScrapsPerSide = 4.0f;

    private readonly float _left;
    private readonly float _top;

    internal ScrapParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        Xd = Xd * 0.1 + xa;
        Yd = Yd * 0.1 + ya;
        Zd = Zd * 0.1 + za;
        Gravity = 1.0f;
        Size /= 2.0f;
        _left = Random.NextFloat() * (ScrapsPerSide - 1.0f) / ScrapsPerSide;
        _top = Random.NextFloat() * (ScrapsPerSide - 1.0f) / ScrapsPerSide;
        Sprite = sprite;
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks) => FullBright;

    internal ScrapParticle Float()
    {
        Gravity = 0.0f;
        Size *= 0.75f;
        Lifetime = System.Math.Max(2, (int)(4.0f / (Random.NextFloat() * 0.5f + 0.5f)));
        return this;
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        TextureAtlasSprite whole = Sprite;
        float width = (float)(whole.GetU1(false) - whole.GetU0(false));
        float height = (float)(whole.GetV1(false) - whole.GetV0(false));
        Uvs.U0 = (float)whole.GetU0(false) + width * _left;
        Uvs.U1 = Uvs.U0 + width / ScrapsPerSide;
        Uvs.V0 = (float)whole.GetV0(false) + height * _top;
        Uvs.V1 = Uvs.V0 + height / ScrapsPerSide;
        Sprite = null;
        base.Render(buffer, camera, partialTicks, xa, ya, za, xa2, za2);
        Sprite = whole;
    }
}
