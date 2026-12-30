using ConsolesForever.Client;
using ConsolesForever.Client.Models.Players;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.Entities.Layers;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Rendering.Mobs.Giants;

internal sealed class GiantRenderer : LivingEntityRenderer
{
    private const float Shadow = 1.8f;
    private const float Size = 4.0f;

    private readonly GiantModel _wide;
    private readonly GiantModel _slim;
    private readonly GiantModel _classic;

    internal GiantRenderer(EntityRenderDispatcher dispatcher) : base(dispatcher, new GiantModel(false, false),
        Shadow)
    {
        _classic = (GiantModel)Model;
        _wide = new GiantModel(false, true);
        _slim = new GiantModel(true, true);
        AddLayer(new GiantItemLayer(this));
        AddLayer(new HumanoidArmorLayer(this));
    }

    internal static Player Player => Minecraft.GetInstance().Player;

    public override ResourceLocation GetTextureLocation(Entity entity) => null;

    public override bool BindTexture(Entity entity) => BindTexture(Player.SkinLocation, Player.GetTexture());

    public override void Render(Entity entity, double x, double y, double z, float yaw, float partialTick)
    {
        Model = (PlayerModelType)Player.GetModelName() switch
        {
            PlayerModelType.Slim64 => _slim,
            PlayerModelType.Slim => _wide,
            _ => _classic
        };
        base.Render(entity, x, y, z, yaw, partialTick);
    }

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(Size, Size, Size);
}
