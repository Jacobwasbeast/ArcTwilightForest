using Arc.Api.Attachments;
using Arc.Api.Registries;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Projectiles;

namespace ArcTwilightForest.Bows;

internal static class ArrowOrigins
{
    private const string BowTag = "Bow";

    private static AttachmentType<string> s_bow;

    internal static void Register()
    {
        s_bow = AttachmentRegistry.Create<string>(new Identifier(TwilightForestMod.Id, "shot_from"))
            .Persistent((tag, bow) => tag.PutString(BowTag, bow), tag => tag.GetString(BowTag)).Register();
    }

    internal static void Mark(Arrow arrow, ForestBowItem bow) =>
        arrow.Attachments().Set(s_bow, Registry.Items.GetId(bow).ToString());

    internal static void Strike(Arrow arrow, Entity target)
    {
        if (arrow.Level.IsClientSide || arrow.Owner is not Player shooter || target is not LivingEntity living ||
            living == shooter || arrow.Attachments().Get(s_bow) is not { } name)
            return;
        if (Registry.Items.Get(new Identifier(name)) is ForestBowItem bow)
            bow.Strike(arrow, shooter, living);
    }
}
