using Arc;
using ArcTwilightForest.Gear;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(Player))]
public static class WornShieldHooks
{
    private const int DisabledTicks = 100;

    [WrapCall("HurtCurrentlyUsedShield", "ItemInstance::GetItem")]
    public static bool Hurting(ItemInstance stack, ref Item result) =>
        KnightmetalShieldItem.TreatAsShield(stack, ref result);

    [Inject("DisableShield", At.Invoke, Target = "LivingEntity::StopUsingItem")]
    public static void Disabling(Player self, bool force, ref CallbackInfo ci)
    {
        if (self.UseItem.GetItem() is KnightmetalShieldItem shield)
            self.Field0x738.AddCooldown(shield, DisabledTicks);
    }
}
