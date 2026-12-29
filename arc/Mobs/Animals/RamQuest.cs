using System;
using Arc.Api.Resource;
using Arc.Api.Util;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Recipes;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Mobs.Animals;

internal sealed class RamQuest : ISimpleSynchronousResourceReloadListener
{
    internal const int ColourCount = 16;
    private const string Name = "twilight/quests/questing_ram";

    private static readonly Item[] s_items = new Item[ColourCount];

    internal static Item[] Wool => s_items;
    internal static ResourceLocation Reward { get; private set; }

    public Identifier GetArcId() => TwilightRegistry.Id(Name);

    public void Apply(IResourceManager manager)
    {
        JsonValue quest = TwilightData.Read(manager, TwilightRegistry.Id(Name + ".json"));
        for (int i = 0; i < ColourCount; ++i)
        {
            JsonValue wanted = quest.Members["items"].Members[DyeColor.FromBlockData(i).GetJavaName()];
            s_items[i] = JavaRecipes.ItemNamed(wanted.Members["item"].Text);
        }

        var reward = new Identifier(quest.Members["reward"].Text);
        Reward = new ResourceLocation(reward.GetNamespace(), reward.GetPath());
    }

    internal static int FindColour(ItemInstance stack) =>
        stack.IsEmpty() ? -1 : Array.IndexOf(s_items, stack.GetItem());
}
