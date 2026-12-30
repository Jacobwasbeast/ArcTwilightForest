using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using ArcTwilightForest.Combat;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Ominous;

internal static class ZombieRemains
{
    private const string NameTag = "name";

    private static AttachmentType<string> s_owner;

    internal static void Register()
    {
        s_owner = AttachmentRegistry.Create<string>(TwilightRegistry.Id("zombified_player"))
            .Persistent((tag, name) => tag.PutString(NameTag, name), tag => tag.GetString(NameTag)).Register();
        ServerLivingEntityEvents.AfterDeath.Register(Rise);
        ServerLivingEntityEvents.AllowDamage.Register(AllowDamage);
    }

    private static void Rise(LivingEntity entity, DamageSource source)
    {
        if (entity is not Player player || source != TwilightDamage.OminousFire)
            return;
        Level level = player.Level;
        var remains = new Zombie(level);
        remains.Attachments().Set(s_owner, player.GetName());
        remains.SetCustomName(player.GetName(), "", false);
        remains.CopyPosition(player);
        remains.SetCanPickUpLoot(true);
        remains.FinalizeMobSpawn(level.GetCurrentDifficultyAt(player.GetCommandSenderBlockPosition()), null, "");
        remains.SetBaby(false);
        level.AddEntity(remains);
    }

    private static bool AllowDamage(LivingEntity entity, DamageSource source, float amount)
    {
        if (source is ForestStrike || source.GetEntity() is not Zombie zombie ||
            zombie.Attachments().Get(s_owner) is not { } owner)
            return true;
        entity.Hurt(ForestStrike.Remains(zombie, entity is Player victim && victim.GetName() == owner), amount);
        return false;
    }
}
