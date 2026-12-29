using ConsolesForever.Client.Models;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal sealed class UnseenHumanoidModel : HumanoidModel
{
    internal UnseenHumanoidModel() : base(new ModelDefinition(), 0.0f, false)
    {
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
    }
}
