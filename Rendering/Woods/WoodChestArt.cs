using System.Collections.Generic;
using ArcTwilightForest.Woods;
using ArcTwilightForest.Woods.Chests;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Woods;

internal sealed class WoodChestArt
{
    private static readonly Dictionary<WoodSpecies, WoodChestArt> s_plain = MakeAll("single", "left", "right");
    private static readonly Dictionary<WoodSpecies, WoodChestArt> s_trapped =
        MakeAll("trapped", "trapped_left", "trapped_right");

    private WoodChestArt(WoodSpecies wood, string single, string left, string right)
    {
        Single = Find(wood, single);
        Left = Find(wood, left);
        Right = Find(wood, right);
    }

    internal ResourceLocation Single { get; }
    internal ResourceLocation Left { get; }
    internal ResourceLocation Right { get; }

    internal static WoodChestArt Of(WoodSpecies wood, bool isTrapped) => (isTrapped ? s_trapped : s_plain)[wood];

    private static Dictionary<WoodSpecies, WoodChestArt> MakeAll(string single, string left, string right)
    {
        var all = new Dictionary<WoodSpecies, WoodChestArt>();
        foreach (WoodSet set in TwilightWoods.All)
            all.Add(set.Species, new WoodChestArt(set.Species, single, left, right));
        return all;
    }

    private static ResourceLocation Find(WoodSpecies wood, string name) =>
        new(TwilightForestMod.Id, "entity/chest/" + wood.ChestArt + "/" + name);
}
