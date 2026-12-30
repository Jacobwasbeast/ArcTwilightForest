using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcTwilightForest.Landmarks;
using ConsolesForever.Core;
using ConsolesForever.Server.Levels;
using ConsolesForever.Server.Players;

namespace ArcTwilightForest.Progression;

internal static class GuardNotice
{
    private const double Range = 64.0;

    internal static Identifier Channel { get; } = TwilightRegistry.Id("guarded");
    internal static ParticleType Spark { get; private set; }

    internal static void Register() => Spark = TwilightRegistry.AddParticle("protection");

    internal static void Show(ServerLevel level, BlockPos pos, LandmarkPlan plan)
    {
        List<BoundingBox> boxes = new();
        foreach (LandmarkPiece piece in plan.Pieces)
        {
            if (piece.Box.IsInside(pos))
                boxes.Add(piece.Box);
        }

        foreach (ServerPlayer viewer in PlayerLookup.Around(level, pos, Range))
        {
            PacketByteBuf buffer = PacketByteBufs.Create().WriteBlockPos(pos).WriteInt(boxes.Count);
            foreach (BoundingBox box in boxes)
                BoxPackets.Write(buffer, box);
            ServerPlayNetworking.Send(viewer, Channel, buffer);
        }
    }
}
