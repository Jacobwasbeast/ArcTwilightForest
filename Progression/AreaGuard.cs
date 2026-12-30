using Arc.Api.Entity.Event;
using Arc.Api.Event.Player;
using Arc.Api.Tags;
using ArcTwilightForest.Landmarks;
using ArcTwilightForest.Mobs.Monsters;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Levels;

namespace ArcTwilightForest.Progression;

internal static class AreaGuard
{
    private static readonly Tag<Block> s_breakable =
        TagRegistry.Block(TwilightRegistry.Id("progression_allow_breaking"));

    internal static void Register()
    {
        PlayerBlockBreakEvents.Before.Register((level, player, pos, state, blockEntity) =>
            s_breakable.Contains(state.GetBlock()) || !Refuses(player, pos));
        UseBlockCallback.Event.Register(Use);
        ServerLivingEntityEvents.AllowDamage.Register(AllowDamage);
    }

    private static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (!Refuses(player, hit.AsBlockPos))
            return InteractionResult.Pass;
        return level.IsClientSide ? InteractionResult.Success : InteractionResult.Fail;
    }

    private static bool AllowDamage(LivingEntity entity, DamageSource source, float amount) =>
        entity is not IEnemy || entity is Kobold || source.GetEntity() is not Player player ||
        !Refuses(player, new BlockPos(entity));

    private static bool Refuses(Player player, BlockPos pos)
    {
        if (LandmarkAtlas.Of(player.Level) is not { } atlas || !ProgressionRule.Binds(player))
            return false;
        if (player.Level is not ServerLevel level)
            return LockView.Of(player).Guards(pos);
        LandmarkLock found = null;
        LandmarkPlan plan = atlas.FindLandmark(pos.X >> 4, pos.Z >> 4,
            plan => plan.Guards(pos) && (found = LandmarkLock.Find(plan, player)) != null);
        if (plan == null)
            return false;
        GuardNotice.Show(level, pos, plan);
        found.Scout.TrySend(level, player, pos);
        return true;
    }
}
