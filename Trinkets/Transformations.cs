using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Items;

namespace ArcTwilightForest.Trinkets;

internal static class Transformations
{
    private const string Vanilla = "minecraft:";
    private const string Forest = TwilightForestMod.Id + ":";

    private static readonly Dictionary<string, ResourceLocation> s_changes = new();

    internal static void Register()
    {
        Add("bat", "raven");
        Add("cave_spider", "swarm_spider");
        Add("chicken", "penguin");
        Add("cow", "deer");
        Add("ghast", "carminite_ghastguard");
        Add("parrot", "tiny_bird");
        Add("pig", "boar");
        Add("rabbit", "dwarf_rabbit");
        Add("sheep", "bighorn_sheep");
        Add("silverfish", "towerwood_borer");
        Add("slime", "maze_slime");
        Add("spider", "hedge_spider");
        Add("vex", "wraith");
        Add("witch", "skeleton_druid");
        Add("wolf", "hostile_wolf");
        Add("zombified_piglin", "minotaur");
    }

    internal static bool TryTransform(LivingEntity target, ItemInstance powder, bool isFree)
    {
        if (target is TamableAnimal pet && pet.IsTame() ||
            !s_changes.TryGetValue(target.GetEncodeId(), out ResourceLocation type) ||
            !EntityChange.TryChange(target, type))
            return false;
        if (!isFree)
            powder.Shrink(1);
        return true;
    }

    private static void Add(string vanilla, string forest)
    {
        s_changes.Add(Vanilla + vanilla, new ResourceLocation(Forest + forest));
        s_changes.Add(Forest + forest, new ResourceLocation(Vanilla + vanilla));
    }
}
