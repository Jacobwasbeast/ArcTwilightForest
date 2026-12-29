using Arc.Api.Attachments;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers;

internal static class StepUp
{
    private const float ExtraHeight = 0.5f;

    private static AttachmentType<bool> s_raised;

    internal static void Register() =>
        s_raised = AttachmentRegistry.Create<bool>(TwilightRegistry.Id("gear_step_up")).Register();

    internal static void Tick(Player player)
    {
        bool isRaised = player.Attachments().Has(s_raised);
        bool shouldRaise = !player.IsSneaking() && TravellersItem.IsWorn(player, TravellersGear.Boots);
        if (isRaised == shouldRaise)
            return;
        if (shouldRaise)
        {
            player.MaxUpStep += ExtraHeight;
            player.Attachments().Set(s_raised, true);
        }
        else
        {
            player.MaxUpStep -= ExtraHeight;
            player.Attachments().Remove(s_raised);
        }
    }
}
