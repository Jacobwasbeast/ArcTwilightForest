using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Travellers;
using ArcTwilightForest.Travellers.Moves;
using ConsolesForever.Client.Input;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;

namespace ArcTwilightForest.Rendering.Travellers.Moves;

internal static class MoveInput
{
    private const float UsingSlowdown = 0.2f;
    private const float SneakSlowdown = 0.3f;

    private static readonly Tag<Item> s_alsoNimble = TagRegistry.Item(
        new Identifier(TwilightForestMod.Id, "travellers_agile_ranger_whitelisted"));

    internal static void Adjust(LocalPlayer player)
    {
        Input input = player.Input;
        GearMotion motion = GearMotion.Of(player);
        if (player.IsUsingItem() && !player.IsPassenger() && IsNimbleWith(player.UseItem.GetItem()) &&
            Upgrades.AgileRanger.IsWorking(player))
            Hasten(input, 1.0f / UsingSlowdown);
        motion.IsStriding = input.MoveForward > 0.0f && Upgrades.StraightAhead.IsWorking(player);
        if (motion.IsStriding)
            input.MoveStrafe /= StraightAhead.Boost;
        if (input.Sneaking && GradualGlide.IsGliding(player, -player.Yd))
            Hasten(input, 1.0f / SneakSlowdown);
        if (player.OnGround && SideStep.TryStep(player, input.MoveStrafe))
            Send(player, input.MoveStrafe > 0.0f ? GearMove.StepLeft : GearMove.StepRight);
        bool isPressed = input.Jumping && !motion.IsJumpHeld;
        motion.IsJumpHeld = input.Jumping;
        bool isAboutToFly = player.JumpTriggerTime > 0 &&
            (player.Abilities.Mayfly || player.IsAllowedToFly() != 0);
        if (!isPressed || isAboutToFly || !DoubleJump.TryLeap(player))
            return;
        WingGust.Blow(player);
        Send(player, GearMove.DoubleJump);
    }

    private static bool IsNimbleWith(Item item) =>
        item is BowItem or CrossbowItem || s_alsoNimble.Contains(item);

    private static void Hasten(Input input, float factor)
    {
        input.MoveForward *= factor;
        input.MoveStrafe *= factor;
    }

    private static void Send(LocalPlayer player, GearMove move) =>
        ClientPlayNetworking.Send(player.PacketListener, GearMoves.Channel,
            PacketByteBufs.Create().WriteByte((byte)move));
}
