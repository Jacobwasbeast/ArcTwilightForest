using Arc.Api.BlockEntities;
using Arc.Api.ObjectBuilder;
using Arc.Api.Recipes;
using Arc.Api.Tool;
using ArcTwilightForest.Building;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Caskets;

internal static class TwilightCaskets
{
    private const float ChestHardness = 3.0f;
    private const float ChestResistance = 100.0f;
    private const float CasketHardness = 5.0f;
    private const float CasketResistance = 1200.0f;

    internal static Block SkullChest { get; private set; }
    internal static Block Keepsake { get; private set; }
    internal static BlockEntityType<CasketBlockEntity> Type { get; private set; }

    internal static void Register()
    {
        SkullChest = BuildingBlocks.Add("skull_chest",
            new CasketBlock(new CasketSounds(TwilightSounds.SkullChestOpen, TwilightSounds.SkullChestClose)),
            MakeSettings(ChestHardness, ChestResistance));
        var keepsake = new KeepsakeCasketBlock(new CasketSounds(TwilightSounds.CasketOpen,
            TwilightSounds.CasketClose));
        Keepsake = BuildingBlocks.Add("keepsake_casket", keepsake, new KeepsakeCasketItem(keepsake),
            MakeSettings(CasketHardness, CasketResistance));
        for (int i = 1; i <= KeepsakeCasketBlock.MostWear; ++i)
        {
            int wear = i;
            TwilightShelves.Blocks.Add(() => MakeWorn(wear));
        }

        Type = TwilightRegistry.AddType("casket", () => new CasketBlockEntity(), SkullChest, Keepsake);
        CraftingRecipeTypeRegistry.Register(TwilightRegistry.Id("casket_repair_recipe"),
            json => new CasketRepairRecipe());
    }

    private static ItemInstance MakeWorn(int wear)
    {
        var casket = new ItemInstance(Keepsake);
        KeepsakeCasketBlock.SetWear(casket, wear);
        return casket;
    }

    private static ArcBlockSettings MakeSettings(float hardness, float resistance) =>
        ArcBlockSettings.Of(Material.Metal).Strength(hardness, resistance).Sounds(SoundType.NetheriteBlock)
            .BreakByTool(ArcToolTags.Pickaxes).BreakByHand(false).NonOpaque();
}
