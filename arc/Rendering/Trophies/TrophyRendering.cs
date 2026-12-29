using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Trophies;

namespace ArcTwilightForest.Rendering.Trophies;

internal static class TrophyRendering
{
    private const float IconLift = 0.25f;
    private const float FloatingLift = 0.75f;
    private const float WideLift = 0.1f;

    private static readonly Dictionary<TrophyKind, DrawnTrophy> s_trophies = new();

    private static readonly IconPlate[] s_plates =
    {
        new("trophy"), new("trophy_minor"), new("trophy_quest")
    };

    internal static DrawnTrophy Find(TrophyKind kind) => s_trophies[kind];

    internal static void Register()
    {
        Add(TwilightTrophies.Naga, new HeadTrophyModel("naga", "nagahead", "head") { Size = 0.5f, Lift = -0.25f });
        Add(TwilightTrophies.Lich, new HeadTrophyModel("lich", "twilightlich64", "head", "hat"));
        Add(TwilightTrophies.Hydra, new HydraTrophyModel());
        Add(TwilightTrophies.UrGhast, new GhastTrophyModel(), FloatingLift);
        Add(TwilightTrophies.KnightPhantom, new PhantomTrophyModel());
        Add(TwilightTrophies.SnowQueen, new HeadTrophyModel("snow_queen", "snowqueen", "head") { Lift = 0.25f });
        Add(TwilightTrophies.Minoshroom,
            new HeadTrophyModel("minoshroom", "minoshroomtaur", "head") { Lift = 0.375f, Reach = 0.56f });
        Add(TwilightTrophies.AlphaYeti,
            new HeadTrophyModel("alpha_yeti_trophy", "yetialpha", "head") { Size = 0.2f, Lift = -1.5f }, WideLift);
        Add(TwilightTrophies.QuestRam, new RamTrophyModel());
        BlockEntityRendererRegistry.Instance.Register(TwilightTrophies.Type, dispatcher => new TrophyRenderer());
    }

    private static void Add(TrophyKind kind, TrophyModel model, float iconLift = IconLift)
    {
        var trophy = new DrawnTrophy(kind, model, s_plates[(int)kind.Rank], iconLift);
        s_trophies.Add(kind, trophy);
        DrawnItems.Register(kind.Item, kind.Name,
            (renderer, stack, holder, transform, alpha, leftHand) => trophy.DrawItem(transform));
    }
}
