using Arc.Api.Content;
using Arc.Api.ObjectBuilder;
using ConsolesForever.Blocks;
using ConsolesForever.Items;

namespace ArcTwilightForest.Experiments;

internal static class TwilightExperiments
{
    private const float Compost = 0.85f;
    private const float Hardness = 0.5f;

    internal static ExperimentBlock Loaf { get; private set; }
    internal static Item Slice { get; private set; }

    internal static void Register()
    {
        Loaf = TwilightRegistry.AddBlock("experiment_115", new ExperimentBlock(),
            ArcBlockSettings.Of(Material.Cake).Strength(Hardness).Sounds(SoundType.Cloth).TicksRandomly().NonOpaque());
        Slice = TwilightRegistry.AddItem("experiment_115", new ExperimentItem(Loaf), TwilightShelves.Food);
        CompostingChanceRegistry.Instance.Add(Slice, Compost);
    }
}
