using System.Collections.Generic;
using Arc.Api.Content;
using Arc.Api.Loot;
using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ArcTwilightForest.Food;
using ConsolesForever.Blocks;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Items;

namespace ArcTwilightForest.Bushes;

internal static class TwilightBushes
{
    private const float Hardness = 0.4f;
    private const float BushCompost = 0.5f;
    private const float BerryCompost = 0.3f;
    private const float SideEffectChance = 0.75f;
    private const float WitherChance = 0.15f;

    internal static List<Block> All { get; } = new();

    internal static void Register()
    {
        AddOreberry("iron", "iron_oreberry_bush_berries", false);
        AddOreberry("gold", "gold_oreberry_bush_berries", false);
        AddOreberry("copper", "copper_oreberry_bush_berries", false);
        AddOreberry("essence", "essence_berry_bush_berries", true);
        foreach (string berry in new[] { "raspberry", "blueberry", "blackberry", "maloberry" })
            AddBerry(berry, new BerryBushBlock(berry + "_bush_berries"), new BerryItem());
        AddTowerBerry("blightberry", new StackingEffect(MobEffects.Regeneration, 8, 1.0f),
            new StackingEffect(MobEffects.Poison, 5, SideEffectChance),
            new StackingEffect(MobEffects.Wither, 5, WitherChance));
        AddTowerBerry("duskberry", new StackingEffect(MobEffects.NightVision, 15, 1.0f),
            new StackingEffect(MobEffects.Blindness, 3, SideEffectChance));
        AddTowerBerry("skyberry", new StackingEffect(MobEffects.Jump, 8, 1.0f),
            new StackingEffect(MobEffects.MovementSlowdown, 3, SideEffectChance));
        AddTowerBerry("stingberry", new StackingEffect(MobEffects.DamageBoost, 10, 1.0f),
            new StackingEffect(MobEffects.DigSlowdown, 10, SideEffectChance));
        foreach (string metal in new[] { "iron_berry", "gold_berry", "copper_berry", "copper_nugget" })
            TwilightRegistry.AddItem(metal, new Item(), TwilightShelves.Items);
        TwilightRegistry.AddItem("essence_berry", new EssenceBerryItem(), TwilightShelves.Items);
        LootTableEvents.ModifyBlockDrops.Register((state, context, drops) =>
        {
            if (state.GetBlock() is BushBlock bush && context.BlockPosition is { } pos &&
                context.Level.GetBlock(pos) == bush)
                drops.Clear();
        });
    }

    private static void AddOreberry(string metal, string berries, bool likesLight)
    {
        AddBush(metal + "_oreberry", new OreberryBushBlock(berries, likesLight), SoundType.Metal);
    }

    private static void AddTowerBerry(string name, params StackingEffect[] effects)
    {
        AddBerry(name, new DarkTowerBerryBushBlock(name + "_bush_berries"), new BerryItem(effects));
    }

    private static void AddBerry(string name, BushBlock bush, Item berry)
    {
        AddBush(name + "_bush", bush, SoundType.Grass);
        TwilightRegistry.AddItem(name, berry, TwilightShelves.Items);
        CompostingChanceRegistry.Instance.Add(bush, BushCompost);
        CompostingChanceRegistry.Instance.Add(berry, BerryCompost);
    }

    private static void AddBush(string name, BushBlock bush, SoundType sound)
    {
        BuildingBlocks.Add(name, bush,
            ArcBlockSettings.Of(Material.Cactus).Strength(Hardness, 0.0f).Sounds(sound).TicksRandomly());
        All.Add(bush);
    }
}
