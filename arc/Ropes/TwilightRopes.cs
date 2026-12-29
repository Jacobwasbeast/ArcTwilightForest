using Arc.Api.ObjectBuilder;
using ArcTwilightForest.Building;
using ConsolesForever.Blocks;

namespace ArcTwilightForest.Ropes;

internal static class TwilightRopes
{
    private const float Hardness = 0.3f;
    private const float Resistance = 3.0f;

    internal static RopeBlock Rope { get; private set; }

    internal static void Register()
    {
        var rope = new RopeBlock();
        Rope = BuildingBlocks.Add("rope", rope, new RopeItem(rope), ArcBlockSettings.Of(Material.Decoration)
            .Strength(Hardness, Resistance).Sounds(SoundType.Cloth).NonOpaque());
    }
}
