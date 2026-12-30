using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Scepters;

internal static class Fortification
{
    private const int CrownRest = 3;
    private const float PitchRange = 0.2f;

    private static AttachmentType<RaisedShields> s_shields;

    internal static void Register()
    {
        s_shields = AttachmentRegistry.Create<RaisedShields>(new Identifier(TwilightForestMod.Id, "raised_shields"))
            .Persistent(RaisedShields.Save, RaisedShields.Load).Synced(RaisedShields.Write, RaisedShields.Read)
            .Register();
        ServerLivingEntityEvents.AllowDamage.Register(AllowDamage);
        ServerTickEvents.EndWorldTick.Register(Tick);
    }

    internal static int GetCount(LivingEntity entity) => entity.Attachments().Get(s_shields)?.Count ?? 0;

    internal static void Raise(LivingEntity entity, int count, bool isTemporary = true)
    {
        if (count > 0)
            entity.Attachments().Set(s_shields, new RaisedShields(count, isTemporary));
        else
            entity.Attachments().Remove(s_shields);
    }

    private static void Tick(ServerLevel level)
    {
        foreach (Player player in level.Players)
        {
            if (player.Attachments().Get(s_shields) is not { } shields || player.Abilities.Invulnerable ||
                MysticCrownItem.IsWornBy(player) && player.TickCount % CrownRest == 0)
                continue;
            if (shields.IsExpiring())
                Lose(player, shields, TwilightSounds.ShieldExpire);
        }
    }

    private static bool AllowDamage(LivingEntity entity, DamageSource source, float amount)
    {
        if (entity.Level.IsClientSide || source.BypassArmorFlag ||
            entity.Attachments().Get(s_shields) is not { } shields)
            return true;
        if (entity.InvulnerableTime > 0)
            return false;
        Lose(entity, shields, TwilightSounds.ShieldBreak);
        ShieldShards.Scatter(source, entity);
        entity.InvulnerableTime = entity.InvulnerableDuration;
        return false;
    }

    private static void Lose(LivingEntity entity, RaisedShields shields, SoundEvent sound)
    {
        shields.Lose();
        if (shields.Count > 0)
            entity.Attachments().Set(s_shields, shields);
        else
            entity.Attachments().Remove(s_shields);
        entity.Level.PlaySound(null, entity.X, entity.Y, entity.Z, sound, SoundSource.Players, 1.0f,
            (entity.Random.NextFloat() - entity.Random.NextFloat()) * PitchRange + 1.0f, TwilightSounds.Range);
    }
}
