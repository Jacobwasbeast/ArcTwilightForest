using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Gear;
using ArcTwilightForest.Mobs.Animals;
using ArcTwilightForest.Mobs.Bosses;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trophies;

internal static class TwilightTrophies
{
    private const float PedestalHardness = 2.0f;
    private const float PedestalResistance = 2000.0f;

    internal static TrophyKind Naga { get; private set; }
    internal static TrophyKind Lich { get; private set; }
    internal static TrophyKind Hydra { get; private set; }
    internal static TrophyKind UrGhast { get; private set; }
    internal static TrophyKind KnightPhantom { get; private set; }
    internal static TrophyKind SnowQueen { get; private set; }
    internal static TrophyKind Minoshroom { get; private set; }
    internal static TrophyKind AlphaYeti { get; private set; }
    internal static TrophyKind QuestRam { get; private set; }
    internal static TrophyKind[] All { get; private set; }
    internal static BlockEntityType<TrophyEntity> Type { get; private set; }
    internal static TrophyPedestalBlock Pedestal { get; private set; }
    internal static ParticleType Anger { get; private set; }

    internal static void Register()
    {
        Anger = TwilightRegistry.AddParticle("angry_lich");
        MakeKinds();
        var blocks = new Block[All.Length * 2];
        for (int i = 0; i < All.Length; ++i)
        {
            TrophyKind kind = All[i];
            kind.Build();
            HeadwearDispensing.Register(kind.Item);
            blocks[i * 2] = BuildingBlocks.Add(kind.Name, kind.Floor, kind.Item, Fragile());
            blocks[i * 2 + 1] = TwilightRegistry.AddBlock(kind.WallName, kind.Wall, Fragile());
        }

        Type = TwilightRegistry.AddType("trophy", () => new TrophyEntity(), blocks);
        Pedestal = BuildingBlocks.Add("trophy_pedestal", new TrophyPedestalBlock(),
            ArcBlockSettings.Of(Material.Stone).Strength(PedestalHardness, PedestalResistance)
                .Sounds(SoundType.Stone).NonOpaque());
    }

    private static void MakeKinds()
    {
        Naga = new TrophyKind("naga", TrophyRank.Gold, 5, new TrophyCry(BossSounds.NagaRattle, 1.25f, 1.2f),
            TrophySparks.Crit);
        Lich = new TrophyKind("lich", TrophyRank.Gold, 6, new TrophyCry(BossSounds.LichAmbient, 0.35f, 1.1f),
            TrophySparks.Rage);
        Hydra = new TrophyKind("hydra", TrophyRank.Gold, 12, new TrophyCry(BossSounds.HydraGrowl, 1.0f, 1.2f),
            (level, pos) => { });
        UrGhast = new TrophyKind("ur_ghast", TrophyRank.Gold, 13,
            new TrophyCry(BossSounds.GhastAmbient, 1.0f, 0.6f), TrophySparks.Redstone)
        {
            Outline = TrophyOutline.Floating
        };
        KnightPhantom = new TrophyKind("knight_phantom", TrophyRank.Iron, 8,
            new TrophyCry(BossSounds.PhantomAmbient, 1.0f, 1.1f), TrophySparks.Shards);
        SnowQueen = new TrophyKind("snow_queen", TrophyRank.Gold, 14,
            new TrophyCry(BossSounds.QueenAmbient, 1.0f, 0.9f), TrophySparks.Snow);
        Minoshroom = new TrophyKind("minoshroom", TrophyRank.Iron, 7,
            new TrophyCry(BossSounds.MinoshroomAmbient, 0.75f, 0.7f), TrophySparks.Dust);
        AlphaYeti = new TrophyKind("alpha_yeti", TrophyRank.Iron, 9,
            new TrophyCry(BossSounds.YetiGrowl, 0.75f, 0.75f), TrophySparks.Sweat)
        {
            RareCry = new TrophyCry(BossSounds.YetiRoar, 0.75f, 0.75f), Outline = TrophyOutline.Wide
        };
        QuestRam = new TrophyKind("quest_ram", TrophyRank.Ironwood, 1,
            new TrophyCry(TwilightAnimals.QuestRam.Voice.Ambient, 1.0f, 0.7f), TrophySparks.Magic);
        All = new[] { Naga, Lich, Minoshroom, Hydra, KnightPhantom, UrGhast, AlphaYeti, SnowQueen, QuestRam };
    }

    private static ArcBlockSettings Fragile() => ArcBlockSettings.Of(Material.Decoration).BreakInstantly();
}
