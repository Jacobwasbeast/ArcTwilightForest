using ArcTwilightForest.Gear;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Bows;

public abstract class ForestBowItem : BowItem
{
    protected const float FullSpeed = 3.0f;
    private const float LeastPower = 0.1f;
    private const double PowerBase = 0.5;
    private const double PowerPerLevel = 0.5;
    private const int BurnSeconds = 100;

    public override Rarity GetRarity(ItemInstance itemInstance) => GearTraits.Uncommon.RarityOf(itemInstance);

    public override void ReleaseUsing(ItemInstance itemInstance, Level level, LivingEntity entity, int timeLeft)
    {
        if (entity is not Player player)
            return;
        ItemInstance ammo = FindProjectile(player);
        bool isCreative = player.Abilities.Instabuild;
        bool isEndless = isCreative || GetLevel(Enchantments.InfinityArrows, itemInstance) > 0;
        if (ammo.IsEmpty())
        {
            if (!isEndless)
                return;
            ammo = new ItemInstance(Items.Arrow);
        }

        float power = GetPowerForTime(GetUseDuration(itemInstance) - timeLeft);
        if (power < LeastPower)
            return;
        bool isFree = isCreative || isEndless && ammo.GetItem() == Items.Arrow;
        if (!level.IsClientSide)
        {
            Shoot(level, player, itemInstance, ammo, power, isFree);
            itemInstance.HurtAndBreak(1, player);
        }

        level.PlaySound(null, player.X, player.Y, player.Z, SoundEvents.ArrowShoot, SoundSource.Players, 1.0f,
            1.0f / (level.Random.NextFloat() * 0.4f + 1.2f) + power * 0.5f, TwilightSounds.Range);
        if (!isFree)
        {
            ammo.Shrink(1);
            if (ammo.IsEmpty())
                player.Inventory.RemoveItem(ammo);
        }

        player.AwardStat(GenericStats.ItemsUsed(this), GenericStats.ParamItemsUsed(player, itemInstance));
    }

    internal virtual void Strike(Arrow arrow, Player shooter, LivingEntity target)
    {
    }

    protected virtual void Shoot(Level level, Player player, ItemInstance bow, ItemInstance ammo, float power,
        bool isFree)
    {
        level.AddEntity(MakeArrow(level, player, bow, ammo, power, FullSpeed, isFree));
    }

    protected virtual Arrow Fletch(Level level, Player player, Arrow plain) => plain;

    protected Arrow MakeArrow(Level level, Player player, ItemInstance bow, ItemInstance ammo, float power,
        float speed, bool isFree)
    {
        Arrow arrow = Fletch(level, player, ((ArrowItem)ammo.GetItem()).CreateArrow(level, ammo, player));
        arrow.ShootFromRotation(player, player.XRot, player.YHeadRot, 0.0f, power * speed, 1.0f);
        if (power >= 1.0f)
            arrow.SetCritArrow(true);
        int strength = GetLevel(Enchantments.PowerArrows, bow);
        if (strength > 0)
            arrow.SetBaseDamage(arrow.BaseDamage + strength * PowerPerLevel + PowerBase);
        int punch = GetLevel(Enchantments.PunchArrows, bow);
        if (punch > 0)
            arrow.SetKnockback(punch);
        if (GetLevel(Enchantments.FlamingArrows, bow) > 0)
            arrow.SetSecondsOnFire(BurnSeconds);
        if (isFree)
            arrow.SetPickup(AbstractRotatedItemProjectilePickup.CreativeOnly);
        ArrowOrigins.Mark(arrow, this);
        return arrow;
    }

    private static int GetLevel(Enchantment enchantment, ItemInstance stack) =>
        EnchantmentHelper.GetItemEnchantmentLevel(enchantment, stack);
}
