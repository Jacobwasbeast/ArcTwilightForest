using ArcTwilightForest.Materials;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Gear;

internal sealed class ArmourMetal
{
    private ArmourMetal(string name, int durability, int[] protection, int enchantability, float toughness,
        Item repair, SoundEvent sound)
    {
        Material = new ArmorMaterial(TwilightForestMod.Id + ":" + name, durability, protection, enchantability,
            sound, toughness, 0.0f);
        Repair = repair;
    }

    internal static ArmourMetal Naga { get; private set; }
    internal static ArmourMetal Ironwood { get; private set; }
    internal static ArmourMetal Fiery { get; private set; }
    internal static ArmourMetal Steeleaf { get; private set; }
    internal static ArmourMetal Knightmetal { get; private set; }
    internal static ArmourMetal Phantom { get; private set; }
    internal static ArmourMetal Yeti { get; private set; }
    internal static ArmourMetal Arctic { get; private set; }
    internal static ArmourMetal Travellers { get; private set; }

    internal ArmorMaterial Material { get; }
    internal Item Repair { get; }

    internal static void Prepare()
    {
        SoundEvent plain = SoundEvents.ArmorEquipGeneric;
        Naga = new ArmourMetal("naga_scale", 21, new[] { 3, 6, 7, 2 }, 15, 0.5f, TwilightMaterials.NagaScale, plain);
        Ironwood = new ArmourMetal("ironwood", 20, new[] { 2, 5, 7, 2 }, 15, 0.0f, TwilightMaterials.IronwoodIngot,
            plain);
        Fiery = new ArmourMetal("fiery", 25, new[] { 4, 7, 9, 4 }, 10, 1.5f, TwilightMaterials.FieryIngot, plain);
        Steeleaf = new ArmourMetal("steeleaf", 10, new[] { 3, 6, 8, 3 }, 9, 0.0f, TwilightMaterials.SteeleafIngot,
            plain);
        Knightmetal = new ArmourMetal("knightmetal", 20, new[] { 3, 6, 8, 3 }, 8, 1.0f,
            TwilightMaterials.KnightmetalIngot, TwilightSounds.KnightmetalEquip);
        Phantom = new ArmourMetal("phantom", 30, new[] { 3, 6, 8, 3 }, 8, 2.5f, TwilightMaterials.KnightmetalIngot,
            plain);
        Yeti = new ArmourMetal("yeti", 20, new[] { 3, 6, 7, 4 }, 15, 3.0f, TwilightMaterials.AlphaYetiFur, plain);
        Arctic = new ArmourMetal("arctic", 10, new[] { 2, 5, 7, 2 }, 8, 2.0f, TwilightMaterials.ArcticFur, plain);
        Travellers = new ArmourMetal("travellers", 12, new[] { 2, 3, 4, 2 }, 0, 0.0f, null, plain);
    }
}
