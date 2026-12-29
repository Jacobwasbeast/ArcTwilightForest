using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ArcTwilightForest.Sounds;
using ConsolesForever.Client.Particles;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Rendering.Particles;

internal sealed class TearParticle : Particle
{
    private const int ItemAtlas = 2;
    private const float TearSize = 20.0f;
    private const float Weight = 0.6f;
    private const int ShortestLife = 60;
    private const int LifeSpread = 40;
    private const int Drops = 50;
    private const float Volume = 0.5f;
    private const float Pitch = 1.65f;

    private static readonly int[] s_drop = { Item.GetId(GameItems.GhastTear) };

    internal TearParticle(Level level, double x, double y, double z) : base(level, x, y, z, 0.0, 0.0, 0.0)
    {
        SetSprite(ItemIcons.Get(GameItems.GhastTear).GetIcon(0));
        Red = Green = Blue = 1.0f;
        Size = TearSize;
        Gravity = Weight;
        Lifetime = ShortestLife + Random.NextInt(LifeSpread);
    }

    public override ulong GetType() => ParticleKind.Particle;

    public override int GetParticleTexture() => ItemAtlas;

    public override void Tick()
    {
        if (OnGround)
            Shatter();
        base.Tick();
    }

    private void Shatter()
    {
        if (Random.NextBoolean())
            Level.PlayLocalSound(X, Y + 1.0, Z, TwilightGhast.TearBreak, SoundSource.Ambient, Volume, Pitch, false,
                TwilightSounds.Range);
        for (int i = 0; i < Drops; ++i)
            Level.AddParticle(ParticleType.ParticleIconCrack, X + Random.NextFloat() - Random.NextFloat(), Y + 0.5,
                Z + Random.NextFloat(), Random.NextGaussian() * 0.1, Random.NextGaussian() * 0.2,
                Random.NextGaussian() * 0.1, s_drop);
        Remove();
    }
}
