using Arc.Api.Attachments;
using ConsolesForever.Core;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal static class LeashedGuards
{
    private const string GuardTag = "guard";

    private static AttachmentType<bool> s_guard;

    internal static void Register() =>
        s_guard = AttachmentRegistry.Create<bool>(TwilightRegistry.Id("leashed_guard"))
            .Persistent((tag, isGuard) => tag.PutBoolean(GuardTag, isGuard), tag => tag.GetBoolean(GuardTag))
            .Register();

    internal static bool IsGuard(Mob mob) => mob.Attachments().Get(s_guard);

    internal static void Place(Level level, BlockPos post, BlockPos pos)
    {
        var zombie = new Zombie(level);
        zombie.SetPersistenceRequired(true);
        zombie.MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, 0.0f, 0.0f);
        zombie.Attachments().Set(s_guard, true);
        zombie.SetLeashedTo(LeashFenceKnotEntity.CreateAndAddKnot(level, post), false);
        level.AddEntity(zombie);
    }
}
