using Arc.Api.Client;
using Arc.Api.Entity;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Mobs;

namespace ArcTwilightForest.Frost;

public sealed class FrostedEffect : MobEffect
{
    private const int Tint = 0x56CBFD;
    private const double Slowdown = -0.15;
    private const int MultiplyTotal = 2;

    internal FrostedEffect() : base(true, MinecraftColours.Rgb(Tint))
    {
        AddAttributeModifier(SharedMonsterAttributes.MovementSpeed,
            AttributeModifierIds.Get(new Identifier(TwilightForestMod.Id + ":frosted_slowdown")), Slowdown,
            MultiplyTotal);
    }

    public override bool IsDurationEffectTick(int duration, int amplifier) => true;

    public override void ApplyEffectTick(LivingEntity entity, int amplifier)
    {
        if (!entity.Level.IsClientSide)
            Freezing.Tick(entity, amplifier);
    }
}
