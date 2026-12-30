using ArcTwilightForest.Combat;
using ArcTwilightForest.Frost;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Progression;

internal readonly record struct BiomePenalty(PenaltyKind Kind, float Strength)
{
    private const int EffectInterval = 60;
    private const int DarkTicks = 200;
    private const int EffectTicks = 100;
    private const float BurnVolume = 1.0f;

    internal void Apply(Player player)
    {
        if (Kind == PenaltyKind.AcidRain)
            Scald(player);
        else if (player.TickCount % EffectInterval == 0)
            Afflict(player);
    }

    private void Scald(Player player)
    {
        if (player.Hurt(TwilightDamage.AcidRain, Strength))
            player.Level.PlaySound(null, player.X, player.Y, player.Z, TwilightSounds.AcidRain, SoundSource.Players,
                BurnVolume, BurnVolume, TwilightSounds.Range);
    }

    private void Afflict(Player player)
    {
        int level = (int)Strength;
        switch (Kind)
        {
            case PenaltyKind.Darkness:
                Add(player, MobEffects.Blindness, DarkTicks, level);
                break;
            case PenaltyKind.Hunger:
                int hunger = player.GetEffect(MobEffects.Hunger) is { } current ? current.Amplifier : 0;
                Add(player, MobEffects.Hunger, EffectTicks, hunger + level);
                break;
            case PenaltyKind.Fire:
                player.SetSecondsOnFire(level);
                break;
            case PenaltyKind.Frost:
                Add(player, TwilightFrost.Frosted, EffectTicks, level);
                break;
        }
    }

    private static void Add(Player player, MobEffect effect, int ticks, int level) =>
        player.AddEffect(new MobEffectInstance(effect, ticks, level, false, true), null);
}
