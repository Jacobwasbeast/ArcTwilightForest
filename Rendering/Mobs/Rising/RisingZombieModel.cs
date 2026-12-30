using ArcTwilightForest.Mobs.Monsters.Rising;
using ConsolesForever.Client.Models.Monsters;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs.Rising;

internal sealed class RisingZombieModel : ZombieModel
{
    private const int LegTicks = 40;

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        base.PrepareMobModel(entity, limbSwing, limbSwingAmount, partialTicks);
        bool hasLegs = ((RisingZombie)entity).Ticks > LegTicks;
        RightLeg.Show = hasLegs;
        LeftLeg.Show = hasLegs;
    }
}
