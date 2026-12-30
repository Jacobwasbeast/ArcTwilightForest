using ArcTwilightForest.Mobs.Animals;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class BirdRenderer : ForestMobRenderer
{
    internal BirdRenderer(EntityRenderDispatcher dispatcher, Model model, float shadow, MobTextures textures) :
        base(dispatcher, model, shadow, textures)
    {
    }

    public override float GetBob(LivingEntity entity, float partialTicks)
    {
        FlapState flap = ((ForestBird)entity).Flap;
        return (Mth.Sin(flap.GetLength(partialTicks)) + 1.0f) * flap.GetStrength(partialTicks);
    }
}
