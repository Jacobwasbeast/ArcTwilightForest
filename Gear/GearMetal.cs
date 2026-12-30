using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcTwilightForest.Gear;

internal sealed class GearMetal
{
    private const int WoodLevel = 0;
    private const int StoneLevel = 1;
    private const int IronLevel = 2;
    private const int DiamondLevel = 3;
    private const int NetheriteLevel = 4;
    private const int ModdedOrdinal = 6;

    private readonly Tag<Item> _repairs;

    private GearMetal(int level, int uses, float speed, float damage, int enchantability, string repairs)
        : this(new ItemTier(level, uses, speed, damage, enchantability, ModdedOrdinal), repairs)
    {
    }

    private GearMetal(ItemTier tier, string repairs)
    {
        Tier = tier;
        _repairs = repairs == null ? null : TagRegistry.Item(new Identifier(TwilightForestMod.Id + ":" + repairs));
    }

    internal static GearMetal Ironwood { get; } =
        new(IronLevel, 512, 6.5f, 2.0f, 25, "repairs_ironwood_tools");

    internal static GearMetal Fiery { get; } = new(NetheriteLevel, 1024, 9.0f, 4.0f, 10, "repairs_fiery_tools");

    internal static GearMetal Steeleaf { get; } =
        new(DiamondLevel, 131, 8.0f, 3.0f, 9, "repairs_steeleaf_tools");

    internal static GearMetal Knightmetal { get; } =
        new(DiamondLevel, 512, 8.0f, 3.0f, 8, "repairs_knightmetal_tools");

    internal static GearMetal Giant { get; } = new(StoneLevel, 1024, 4.0f, 1.0f, 5, "repairs_giant_tools");
    internal static GearMetal Ice { get; } = new(WoodLevel, 32, 1.0f, 3.5f, 5, "repairs_ice_tools");
    internal static GearMetal Glass { get; } = new(WoodLevel, 1, 1.0f, 36.0f, 30, null);
    internal static GearMetal Diamond { get; } = new(ItemTier.Diamond, null);

    internal ItemTier Tier { get; }

    internal bool Repairs(ItemInstance stack) => _repairs != null && _repairs.Contains(stack.GetItem());
}
