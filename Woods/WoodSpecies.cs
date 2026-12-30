using ConsolesForever.Blocks;

namespace ArcTwilightForest.Woods;

internal sealed record WoodSpecies(string Name, MaterialColor Heart, MaterialColor Bark, MaterialColor Planks)
{
    internal string WallSignName { get; init; } = Name + "_wall_sign";
    internal string ChestArt { get; init; } = Name;
}
