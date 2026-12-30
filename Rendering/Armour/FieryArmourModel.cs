using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Armour;

internal sealed class FieryArmourModel : ForestArmourModel
{
    private const float FullLight = 240.0f;
    private const int LightWidth = 65536;

    internal FieryArmourModel(float grow) : base(grow)
    {
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        GlStateManager.MultiTexCoord2f(FullLight, FullLight);
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
        int light = entity.GetLightColor();
        GlStateManager.MultiTexCoord2f(light % LightWidth, light / LightWidth);
    }
}
