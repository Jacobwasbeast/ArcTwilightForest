using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;
using ConsolesForever.Items.Food;

namespace ArcTwilightForest.Plants;

internal static class TwilightPlants
{
    private const int Ignition = 60;
    private const int Burning = 100;
    private const int MushgloomLight = 3;
    private const float LightCompost = 0.1f;
    private const float CommonCompost = 0.3f;
    private const float RichCompost = 0.5f;
    private const float FungusCompost = 0.65f;
    private const int GlowTicks = 100;
    private const float GlowChance = 0.75f;

    internal static Block MossPatch { get; private set; }
    internal static Block CloverPatch { get; private set; }
    internal static Block Fiddlehead { get; private set; }
    internal static Block PottedFiddlehead { get; private set; }
    internal static Block Mushgloom { get; private set; }
    internal static FallenLeavesBlock FallenLeaves { get; private set; }
    internal static Item Torchberries { get; private set; }
    internal static List<Block> Cutouts { get; } = new();

    internal static void Register()
    {
        MossPatch = Add("moss_patch", new MossPatchBlock(), SoundType.Grass, RichCompost);
        Block mayapple = Add("mayapple", new ForestPlantBlock(Material.Plant,
            AABB.NewPermanent(0.25, 0.0, 0.25, 0.8125, 0.375, 0.8125)), SoundType.Grass, CommonCompost);
        CloverPatch = Add("clover_patch", new PatchBlock(), SoundType.Grass, CommonCompost);
        Fiddlehead = Add("fiddlehead", new ForestPlantBlock(Material.ReplaceablePlant,
            AABB.NewPermanent(0.1875, 0.0, 0.1875, 0.8125, 0.875, 0.8125)), SoundType.Grass, CommonCompost);
        Mushgloom = BuildingBlocks.Add("mushgloom", new MushgloomBlock(),
            MakeSettings(SoundType.Fungus).Luminance(MushgloomLight).TicksRandomly());
        CompostingChanceRegistry.Instance.Add(Mushgloom, FungusCompost);
        Block torchberryPlant = Add("torchberry_plant", new TorchberryPlantBlock(), SoundType.Roots, RichCompost);
        FallenLeaves = new FallenLeavesBlock();
        BuildingBlocks.Add("fallen_leaves", FallenLeaves, new FallenLeavesItem(FallenLeaves),
            MakeSettings(SoundType.Grass));
        SetFuel(FallenLeaves, LightCompost);
        Block rootStrand = Add("root_strand", new RootStrandBlock(), SoundType.Roots, CommonCompost);
        PottedFiddlehead = AddPot("fiddlehead", Fiddlehead);
        Cutouts.AddRange(new[]
        {
            CloverPatch, mayapple, Fiddlehead, Mushgloom, torchberryPlant, FallenLeaves, rootStrand, PottedFiddlehead,
            AddPot("mayapple", mayapple), AddPot("mushgloom", Mushgloom)
        });
        Torchberries = TwilightRegistry.AddItem("torchberries", new FoodItem(0, 0.0f, false).SetCanAlwaysEat()
            .SetEatEffect(new MobEffectInstance(MobEffects.Glowing, GlowTicks, 0), GlowChance), TwilightShelves.Items);
        CompostingChanceRegistry.Instance.Add(Torchberries, CommonCompost);
    }

    private static T Add<T>(string name, T block, SoundType sound, float compost) where T : Block
    {
        BuildingBlocks.Add(name, block, MakeSettings(sound));
        SetFuel(block, compost);
        return block;
    }

    private static void SetFuel(Block block, float compost)
    {
        CompostingChanceRegistry.Instance.Add(block, compost);
        FlammableBlockRegistry.GetDefaultInstance().Add(block, Ignition, Burning);
    }

    private static Block AddPot(string name, Block plant)
    {
        return TwilightRegistry.AddBlock("potted_" + name, new PottedPlantBlock(plant),
            ArcBlockSettings.Of(Material.Decoration).BreakInstantly());
    }

    private static ArcBlockSettings MakeSettings(SoundType sound)
    {
        return ArcBlockSettings.Of(Material.Plant).BreakInstantly().Sounds(sound);
    }
}
