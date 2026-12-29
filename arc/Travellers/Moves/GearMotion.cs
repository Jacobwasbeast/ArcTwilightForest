using Arc.Api.Attachments;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Travellers.Moves;

internal sealed class GearMotion
{
    private const int LongAgo = -1000;

    private static AttachmentType<GearMotion> s_type;

    internal bool CanDoubleJump { get; set; }
    internal bool HasSoftLanding { get; set; }
    internal bool IsStriding { get; set; }
    internal bool IsJumpHeld { get; set; }
    internal bool IsStepRecharging { get; set; }
    internal bool IsZooming { get; set; }
    internal double Bounce { get; set; }
    internal double Rebound { get; set; }
    internal double JumpBoost { get; set; }
    internal float LastStrafe { get; set; }
    internal float LastStrafeSide { get; set; }
    internal int LastStrafeTick { get; set; } = LongAgo;
    internal int LastStepTick { get; set; } = LongAgo;
    internal int MoveEndTick { get; set; } = LongAgo;
    internal GearMove Move { get; set; }
    internal double LastX { get; set; }
    internal double LastY { get; set; }
    internal double LastZ { get; set; }

    internal static void Register() => s_type = AttachmentRegistry
        .Create<GearMotion>(TwilightRegistry.Id("gear_motion")).InitialValue(() => new GearMotion()).Register();

    internal static GearMotion Of(Player player) => player.Attachments().GetOrCreate(s_type);
}
