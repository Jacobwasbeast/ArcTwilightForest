using Arc.Api.Client.Particles;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Castle;
using ArcTwilightForest.Clouds;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Frost;
using ArcTwilightForest.GhastTrap;
using ArcTwilightForest.Jets;
using ArcTwilightForest.MagicWood;
using ArcTwilightForest.Mobs.Bosses.AuroraPalace;
using ArcTwilightForest.Mobs.Bosses.DarkTower;
using ArcTwilightForest.Mobs.Monsters;
using ArcTwilightForest.Mobs.Monsters.Ice;
using ArcTwilightForest.Plants;
using ArcTwilightForest.Progression;
using ArcTwilightForest.Racks;
using ArcTwilightForest.Scepters;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Moves;
using ArcTwilightForest.Trees;
using ArcTwilightForest.Trophies;

namespace ArcTwilightForest.Rendering.Particles;

internal static class TwilightParticles
{
    internal static void Register()
    {
        ParticleFactoryRegistry factories = ParticleFactoryRegistry.Instance;
        factories.Register(TwilightCritters.Spark, sprites => new GlowProvider(sprites, false, false));
        factories.Register(TwilightCritters.WanderingSpark, sprites => new GlowProvider(sprites, true, true));
        factories.Register(TwilightCritters.RoamingSpark, sprites => new GlowProvider(sprites, true, false));
        factories.Register(CoreSparks.Log, sprites => new CoreProvider(sprites));
        factories.Register(CoreSparks.Sorted, sprites => new SortingProvider(sprites, SortingLook.Sorted));
        factories.Register(CoreSparks.Transformed,
            sprites => new SortingProvider(sprites, SortingLook.Transformed));
        factories.Register(CloudPuffs.Puff, new CloudPuffProvider());
        factories.Register(JetSparks.HugeSmoke, new HugeSmokeProvider());
        factories.Register(JetSparks.LargeFlame, new LargeFlameProvider());
        factories.Register(TwilightMonsters.MazestoneDust,
            new BlockDustProvider(TwilightRegistry.FindBlock("mazestone_brick")));
        factories.Register(CandleFlames.Small, new SmallFlameProvider());
        factories.Register(CandleFlames.Dim, sprites => new PaintedFlameProvider(sprites));
        factories.Register(CandleFlames.Ominous, sprites => new PaintedFlameProvider(sprites));
        factories.Register(TwilightFrost.Snow, sprites => new SnowProvider(sprites, false));
        factories.Register(TwilightFrost.Warning,
            sprites => new SnowWarningProvider(sprites, SnowWarningProvider.ShortLife));
        factories.Register(TwilightFrost.LongWarning,
            sprites => new SnowWarningProvider(sprites, SnowWarningProvider.LongLife));
        factories.Register(TwilightTrophies.Anger, sprites => new AngerProvider(sprites));
        factories.Register(IceMonsters.Flake, sprites => new SnowProvider(sprites, true));
        factories.Register(TwilightTraps.Beam, sprites => new TrapBeamProvider(sprites));
        factories.Register(TwilightScepters.Dust, new MagicDustProvider());
        factories.Register(TwilightScepters.Orb, sprites => new ScrapProvider(sprites, false));
        factories.Register(TwilightScepters.ShieldShard, sprites => new ScrapProvider(sprites, true));
        factories.Register(DoubleJump.Puff, new WingPuffProvider());
        factories.Register(PerfectDodge.Spark, new DodgeProvider());
        factories.Register(TwilightRacks.Haze, new HazeProvider());
        factories.Register(TwilightQueen.Beam, sprites => new IceBeamProvider(sprites));
        factories.Register(TwilightGhast.Tear, new TearProvider());
        factories.Register(LeafLitter.Leaf, sprites => new FallenLeafProvider(sprites));
        factories.Register(TransformationLeafBlock.Rune, new LeafRuneProvider());
        factories.Register(GuardNotice.Spark, new GuardSparkProvider());
        factories.Register(TwilightCastle.Annihilate, sprites => new AnnihilateProvider(sprites));
    }
}
