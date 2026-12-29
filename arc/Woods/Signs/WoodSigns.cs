using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using Arc.Api.Tool;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Items;

namespace ArcTwilightForest.Woods.Signs;

internal static class WoodSigns
{
    private const float Hardness = 1.0f;
    private const int SignFuel = 200;
    private const int HangingSignFuel = 800;

    internal static void Register(WoodSet wood)
    {
        string name = wood.Species.Name;
        string id = TwilightRegistry.Id(name).ToString();
        ArcBlockSettings settings = ArcBlockSettings.Of(Material.Wood, wood.Species.Planks).Strength(Hardness)
            .Sounds(SoundType.Wood).BreakByTool(ArcToolTags.Axes).NonOpaque();
        Block standing = TwilightRegistry.AddBlock(name + "_sign",
            new StandingSignBlock().SetWood(id, wood.Planks), settings);
        Block wall = TwilightRegistry.AddBlock(wood.Species.WallSignName,
            new WallSignBlock().SetWood(id, wood.Planks), settings);
        AddItem(name + "_sign", new SignItem(standing, wall), SignFuel, standing, wall);
        Block ceiling = TwilightRegistry.AddBlock(name + "_hanging_sign",
            new CeilingHangingSignBlock().SetWood(id, wood.StrippedLog), settings);
        Block bracket = TwilightRegistry.AddBlock(name + "_wall_hanging_sign",
            new WallHangingSignBlock().SetWood(id, wood.StrippedLog), settings);
        AddItem(name + "_hanging_sign", new HangingSignItem(ceiling, bracket), HangingSignFuel, ceiling, bracket);
    }

    private static void AddItem(string name, Item item, int fuel, Block free, Block wall)
    {
        TwilightRegistry.AddItem(name, item, TwilightShelves.Blocks);
        FuelRegistry.Instance.Add(item, fuel);
        string id = TwilightRegistry.Id(name).ToString();
        Item.MapBlockItem(free, id);
        Item.MapBlockItem(wall, id);
    }
}
