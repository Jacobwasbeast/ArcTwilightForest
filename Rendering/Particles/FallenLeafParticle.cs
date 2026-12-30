using System;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class FallenLeafParticle : Particle
{
    private const int ItemAtlas = 2;
    private const int FullBright = 240 | 240 << 16;
    private const int ShortestLife = 160;
    private const float ExtraLife = 30.0f;
    private const float FadeTicks = 20.0f;
    private const float Shrink = 0.75f;
    private const float QuadSize = 0.1f;
    private const double OldMotion = 0.1;
    private const double NewMotion = 0.4;
    private const double Friction = 0.7;
    private const double Fall = 0.02;
    private const double Nudge = 0.001;
    private const float Pull = 0.005f;
    private const int PullOdds = 5;
    private const float Turn = 5.0f;

    private readonly double _homeX;
    private readonly double _homeZ;
    private readonly float _tilt;
    private float _turn;

    internal FallenLeafParticle(Level level, double x, double y, double z, double xa, double ya, double za,
        TextureAtlasSprite sprite, int color) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        _homeX = x;
        _homeZ = z;
        Xd = Xd * OldMotion + xa * NewMotion;
        Yd = Yd * OldMotion + ya * NewMotion;
        Zd = Zd * OldMotion + za * NewMotion;
        SetColor((color >> 16 & 0xFF) / 255.0f, (color >> 8 & 0xFF) / 255.0f, (color & 0xFF) / 255.0f);
        Alpha = 0.0f;
        Size *= Shrink * QuadSize;
        Lifetime = ShortestLife + (int)(Random.NextFloat() * ExtraLife);
        _tilt = Random.NextFloat() * 2.0f - 1.0f;
        SetSprite(sprite);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override int GetLightColor(float partialTicks) => FullBright;

    public override void Tick()
    {
        Xo = X;
        Yo = Y;
        Zo = Z;
        if (Age++ >= Lifetime)
        {
            Remove();
            return;
        }

        Alpha = Math.Clamp(Math.Min(Age, Lifetime - Age) / FadeTicks, 0.0f, 1.0f);
        Move(Xd, Yd, Zd);
        Yd = Yd * Friction - Fall;
        if (OnGround)
        {
            Xd *= Friction;
            Zd *= Friction;
            return;
        }

        _turn += Turn;
        Xd = Drift(Xd, _homeX - X);
        Zd = Drift(Zd, _homeZ - Z);
    }

    public override void Render(BufferBuilder buffer, Entity camera, float partialTicks, float xa, float ya, float za,
        float xa2, float za2)
    {
        float x = (float)(Xo + (X - Xo) * partialTicks - XOff);
        float y = (float)(Yo + (Y - Yo) * partialTicks - YOff);
        float z = (float)(Zo + (Z - Zo) * partialTicks - ZOff);
        float yaw = Mth.Cos(_turn * Mth.DegToRad);
        float width = Mth.Cos(yaw) * Size;
        float depth = -Mth.Sin(yaw) * Size;
        float cos = Mth.Cos(_tilt);
        float sin = Mth.Sin(_tilt);
        buffer.SetColor(Red, Green, Blue, Alpha);
        buffer.Tex2(FullBright);
        for (int side = 1; side >= -1; side -= 2)
        {
            for (int corner = 0; corner < 4; ++corner)
            {
                float right = (corner is 0 or 1 ? 1.0f : -1.0f) * side;
                float up = corner is 1 or 2 ? 1.0f : -1.0f;
                buffer.VertexUV(x + right * width * cos - up * Size * sin, y + right * width * sin + up * Size * cos,
                    z + right * depth, right > 0.0f ? Sprite.GetU1(false) : Sprite.GetU0(false),
                    up > 0.0f ? Sprite.GetV0(false) : Sprite.GetV1(false));
            }
        }
    }

    private double Drift(double motion, double home)
    {
        if (motion == 0.0)
            motion = Random.NextBoolean() ? Nudge : -Nudge;
        return Random.NextInt(PullOdds) == 0 ? motion + Math.Sign(home) * Random.NextFloat() * Pull : motion;
    }
}
