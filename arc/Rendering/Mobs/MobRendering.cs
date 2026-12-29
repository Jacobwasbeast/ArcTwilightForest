using System;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs;
using ArcTwilightForest.Mobs.Animals;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal static class MobRendering
{
    private const float LargeShadow = 0.7f;
    private const float SmallShadow = 0.3f;
    private const float PenguinShadow = 0.375f;

    internal delegate EntityRenderer RendererMaker(EntityRenderDispatcher dispatcher);

    internal static void Register()
    {
        AddPlain(TwilightAnimals.Boar, () => new FourLeggedModel("boar", new YoungPose(false, 4.0f, 4.0f)),
            LargeShadow, new MobTextures("wildboar"));
        AddPlain(TwilightAnimals.Deer, () => new DeerModel(), LargeShadow, new MobTextures("wilddeer"));
        AddPlain(TwilightAnimals.Squirrel, () => new SquirrelModel(), SmallShadow, new MobTextures("squirrel2"));
        Add(TwilightAnimals.QuestRam, dispatcher => new QuestRamRenderer(dispatcher));
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Crosshair, TwilightRegistry.Id("quest_ram"), RamHint.Draw);
        Add(TwilightAnimals.Bighorn, dispatcher => new BighornRenderer(dispatcher, LargeShadow));
        AddBird(TwilightAnimals.Penguin, () => new PenguinModel(), PenguinShadow, new MobTextures("penguin"));
        AddBird(TwilightAnimals.Raven, () => new BirdModel("raven", "leg", 1.0f, true), SmallShadow,
            new MobTextures("raven"));
        AddBird(TwilightAnimals.TinyBird, () => new BirdModel("tiny_bird", "foot", 0.5f, false), SmallShadow,
            new MobTextures("tinybird", TinyBird.Variants));
        AddPlain(TwilightAnimals.DwarfRabbit,
            () => new FourLeggedModel("dwarf_rabbit", new YoungPose(true, 8.5f, 0.0f)), SmallShadow,
            new MobTextures("bunny", DwarfRabbit.Variants));
    }

    private static void AddPlain(MobKind kind, Func<Model> model, float shadow, MobTextures textures) =>
        Add(kind, dispatcher => new ForestMobRenderer(dispatcher, model(), shadow, textures));

    private static void AddBird(MobKind kind, Func<Model> model, float shadow, MobTextures textures) =>
        Add(kind, dispatcher => new BirdRenderer(dispatcher, model(), shadow, textures));

    internal static void Add(MobKind kind, RendererMaker make) =>
        EntityRendererRegistry.Instance.Register(kind.Type, (dispatcher, context) => make(dispatcher));
}
