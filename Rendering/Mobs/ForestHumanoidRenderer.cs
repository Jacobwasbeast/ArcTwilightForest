using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal class ForestHumanoidRenderer : HumanoidMobRenderer
{
    private const float InnerArmour = 0.25f;
    private const float OuterArmour = 0.65f;

    private readonly ResourceLocation _texture;

    internal ForestHumanoidRenderer(EntityRenderDispatcher dispatcher, HumanoidModel model, float shadow,
        string texture) : base(dispatcher, model, shadow)
    {
        _texture = MobTextures.Find(texture);
    }

    public override ResourceLocation GetTextureLocation(Entity entity) => _texture;

    internal ForestHumanoidRenderer WearArmour()
    {
        var model = (HumanoidModel)Model;
        AddLayer(new HumanoidArmorLayer(this)
        {
            ModelArmorInner = new PosedArmourModel(model, InnerArmour),
            ModelArmor = new PosedArmourModel(model, OuterArmour)
        });
        return this;
    }
}
