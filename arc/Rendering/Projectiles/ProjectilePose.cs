using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Projectiles;

internal static class ProjectilePose
{
    internal static float GetYaw(Entity entity, float partialTick) =>
        entity.YRotO + (entity.YRot - entity.YRotO) * partialTick;

    internal static float GetPitch(Entity entity, float partialTick) =>
        entity.XRotO + (entity.XRot - entity.XRotO) * partialTick;
}
