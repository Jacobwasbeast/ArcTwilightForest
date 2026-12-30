using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Trinkets;

public sealed class TransformationPowderItem : Item
{
    private const double Reach = 2.0;
    private const int Sparks = 30;

    internal TransformationPowderItem()
    {
    }

    public override string GetUseTooltip(ItemTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool InteractEnemy(ItemInstance itemInstance, Player player, LivingEntity target,
        InteractionHand hand)
    {
        return !player.Level.IsClientSide && target.IsAlive() &&
               Transformations.TryTransform(target, itemInstance, player.Abilities.Instabuild);
    }

    public override InteractionResultHolder Use(Level level, Player player, InteractionHand hand)
    {
        if (level.IsClientSide)
            Scatter(level, player);
        return new InteractionResultHolder(InteractionResult.Success, player.GetItemInHand(hand));
    }

    private static void Scatter(Level level, Player player)
    {
        Vec3 look = player.GetLookAngle();
        double x = player.X + look.X * Reach;
        double y = player.Y + player.GetEyeHeight() + look.Y * Reach;
        double z = player.Z + look.Z * Reach;
        for (int i = 0; i < Sparks; ++i)
            level.AddParticle(ParticleType.ParticleCrit, x + Stray(level), y + Stray(level), z + Stray(level), 0.0,
                0.0, 0.0, null);
    }

    private static double Stray(Level level) => level.Random.NextFloat() * 2.0 - 1.0;
}
