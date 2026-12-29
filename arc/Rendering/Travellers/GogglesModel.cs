using ArcTwilightForest.Rendering.Armour;

namespace ArcTwilightForest.Rendering.Travellers;

internal sealed class GogglesModel : ForestArmourModel
{
    private const float Grow = 1.0f;

    internal GogglesModel() : base(Grow)
    {
        Hat.Cubes.Clear();
        CompileSkinnedDrawlist();
    }
}
