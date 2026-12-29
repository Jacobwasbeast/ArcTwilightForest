using ArcTwilightForest.Rendering.Armour;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Travellers;

internal sealed class VestModel : ForestArmourModel
{
    private const float Grow = 0.295f;
    private const float SlimShoulder = 2.5f;

    internal VestModel(bool hasVest, bool hasGloves, bool isSlim) : base(Grow)
    {
        if (!hasVest)
            Body.Cubes.Clear();
        RightArm.Cubes.Clear();
        LeftArm.Cubes.Clear();
        if (hasGloves)
        {
            AddSleeve(RightArm, isSlim ? -2.0f : -3.0f, isSlim);
            AddSleeve(LeftArm, -1.0f, isSlim);
        }

        CompileSkinnedDrawlist();
    }

    private static void AddSleeve(ModelPart arm, float x, bool isSlim)
    {
        if (isSlim)
        {
            arm.TexOffs(40, 0);
            arm.Y = SlimShoulder;
        }

        arm.AddBox(x, -2.0f, -2.0f, isSlim ? 3 : 4, 12, 4, Grow);
    }
}
