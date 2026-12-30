using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Items;

namespace ArcTwilightForest.Building;

internal static class BuildingBlocks
{
    internal static T Add<T>(string name, T block, ArcBlockSettings settings) where T : Block
    {
        return Add(name, block, new BlockItem(block), settings);
    }

    internal static T Add<T>(string name, T block, Item item, ArcBlockSettings settings) where T : Block
    {
        TwilightRegistry.AddBlock(name, block, settings);
        TwilightRegistry.AddItem(name, item, TwilightShelves.Blocks);
        Item.MapBlockItem(block, TwilightRegistry.Id(name).ToString());
        return block;
    }

    internal static Block AddCube(string name, ArcBlockSettings settings)
    {
        return Add(name, new Block(settings.GetMaterial()), settings);
    }

    internal static Block AddPillar(string name, ArcBlockSettings settings)
    {
        return Add(name, new RotatedPillarBlockImpl(settings.GetMaterial()), settings);
    }

    internal static StairBlock AddStairs(string name, Block full, ArcBlockSettings settings)
    {
        return Add(name, new StairBlock(full.DefaultBlockState), settings);
    }

    internal static SlabBlock AddSlab(string name, Material material, MaterialColor color, ArcBlockSettings settings)
    {
        var half = new SlabBlock(material, color, LegacyFamily.None, 0);
        var whole = new SlabBlock(half, null);
        TwilightRegistry.AddBlock(name, half, settings);
        TwilightRegistry.AddBlock("double_" + name, whole, settings);
        whole.SetIdentity(TwilightForestMod.Id + ":" + name, "");
        TwilightRegistry.AddItem(name, new SlabBlockItem(half), TwilightShelves.Blocks);
        return half;
    }
}
