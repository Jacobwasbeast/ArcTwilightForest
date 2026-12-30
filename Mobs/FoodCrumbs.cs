using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs;

internal static class FoodCrumbs
{
    private const int Count = 8;
    private const double Spread = 0.1;
    private const double Lift = 0.1;
    private const double Rise = 0.05;
    private const double MouthWidth = 0.3;
    private const double MouthDrop = 0.6;
    private const double MouthTop = 0.3;
    private const double MouthReach = 0.6;

    internal static void Show(LivingEntity eater, ItemInstance food)
    {
        if (food.IsEmpty())
            return;
        Random random = eater.GetRandom();
        float pitch = -eater.XRot * Mth.DegToRad;
        float yaw = -eater.YHeadRot * Mth.DegToRad;
        int[] crumb = food.IsStackedByData()
            ? new[] { Item.GetId(food.GetItem()), food.AuxValue }
            : new[] { Item.GetId(food.GetItem()) };
        for (int i = 0; i < Count; ++i)
        {
            Vec3 speed = Vec3.NewTemp((random.NextDouble() - 0.5) * Spread, random.NextDouble() * Spread + Lift, 0.0)
                .XRot(pitch).YRot(yaw);
            Vec3 mouth = Vec3.NewTemp((random.NextDouble() - 0.5) * MouthWidth,
                -random.NextDouble() * MouthDrop - MouthTop, MouthReach).XRot(pitch).YRot(yaw);
            eater.Level.AddParticle(ParticleType.ParticleIconCrack, eater.X + mouth.X,
                eater.Y + eater.GetEyeHeight() + mouth.Y, eater.Z + mouth.Z, speed.X, speed.Y + Rise, speed.Z, crumb);
        }
    }
}
