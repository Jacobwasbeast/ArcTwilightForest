using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Rendering.Mobs;

internal class HostileWolfRenderer : MobRenderer
{
    private readonly ResourceLocation _calm;
    private readonly ResourceLocation _angry;
    private readonly float _size;

    internal HostileWolfRenderer(EntityRenderDispatcher dispatcher, float shadow, ResourceLocation calm,
        ResourceLocation angry, float size) : base(dispatcher, new HostileWolfModel(), shadow)
    {
        _calm = calm;
        _angry = angry;
        _size = size;
    }

    public override ResourceLocation GetTextureLocation(Entity entity) =>
        ((Mob)entity).IsAggressive() ? _angry : _calm;

    public override float GetBob(LivingEntity entity, float partialTicks) =>
        ((Mob)entity).IsAggressive() ? HostileWolf.RaisedTail : HostileWolf.LoweredTail;

    public override void Scale(LivingEntity entity, float partialTicks) => GlStateManager.Scalef(_size, _size, _size);
}
