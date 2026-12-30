using ArcTwilightForest.Mobs.Monsters.Goblins;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Packs;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class LowerGoblinKnightModel : ShapeHumanoidModel
{
    private readonly ModelPart _tunic;

    internal LowerGoblinKnightModel() : base("lower_goblin_knight") => _tunic = Part("tunic");

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        var knight = (LowerGoblinKnight)entity;
        bool isRidden = knight.GetPassengers().Count > 0;
        if (isRidden)
            TurnHead(0.0f, 0.0f);
        else
            TurnHead(netHeadYaw, headPitch);
        SwingLegs(limbSwing, limbSwingAmount);
        if (isRidden || knight.HasArmour)
        {
            PoseArm(RightArm, 0.0f);
            PoseArm(LeftArm, 0.0f);
        }
        else
            SwingArms(limbSwing, limbSwingAmount, ageInTicks);

        _tunic.Show = knight.HasArmour;
    }
}
