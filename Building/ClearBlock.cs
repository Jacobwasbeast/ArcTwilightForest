using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;

namespace ArcTwilightForest.Building;

public sealed class ClearBlock : HalfTransparentBlock
{
    internal ClearBlock(string name) : base(name, Material.Glass, false) => DerivedInit();
}
