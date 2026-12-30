using System;
using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Networking;
using ArcTwilightForest.Landmarks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcTwilightForest.Progression;

internal sealed class LockView
{
    private static AttachmentType<LockView> s_type;

    private readonly GuardedBox[] _boxes;

    private LockView(bool isEnforced, LandmarkPlan plan, GuardedBox[] boxes)
    {
        IsEnforced = isEnforced;
        Plan = plan;
        _boxes = boxes;
    }

    internal bool IsEnforced { get; }
    internal LandmarkPlan Plan { get; }
    internal IReadOnlyList<GuardedBox> Boxes => _boxes;

    private static LockView Open { get; } = new(false, null, Array.Empty<GuardedBox>());

    internal static void Register() => s_type = AttachmentRegistry.Create<LockView>(TwilightRegistry.Id("locks"))
        .Synced(Write, Read, AttachmentAudience.Owner).Register();

    internal static LockView Of(Player player) => player.Attachments().Get(s_type) ?? Open;

    internal static void Update(Player player, bool isEnforced, LandmarkPlan plan)
    {
        LockView current = Of(player);
        if (current.IsEnforced != isEnforced || current.Plan != plan)
            player.Attachments().Set(s_type, new LockView(isEnforced, plan, List(plan)));
    }

    internal bool Guards(BlockPos pos) => Array.Exists(_boxes, piece => piece.IsGuarded && piece.Box.IsInside(pos));

    private static GuardedBox[] List(LandmarkPlan plan)
    {
        if (plan == null)
            return Array.Empty<GuardedBox>();
        var boxes = new GuardedBox[plan.Pieces.Count];
        for (int i = 0; i < boxes.Length; ++i)
            boxes[i] = new GuardedBox(plan.Pieces[i].Box, plan.Pieces[i].IsGuarded);
        return boxes;
    }

    private static void Write(PacketByteBuf buffer, LockView view)
    {
        buffer.WriteBoolean(view.IsEnforced).WriteInt(view._boxes.Length);
        foreach (GuardedBox piece in view._boxes)
            BoxPackets.Write(buffer.WriteBoolean(piece.IsGuarded), piece.Box);
    }

    private static LockView Read(PacketByteBuf buffer)
    {
        bool isEnforced = buffer.ReadBoolean();
        var boxes = new GuardedBox[buffer.ReadInt()];
        for (int i = 0; i < boxes.Length; ++i)
        {
            bool isGuarded = buffer.ReadBoolean();
            boxes[i] = new GuardedBox(BoxPackets.Read(buffer), isGuarded);
        }

        return new LockView(isEnforced, null, boxes);
    }
}
