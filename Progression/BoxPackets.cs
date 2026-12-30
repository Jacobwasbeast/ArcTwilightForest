using Arc.Api.Networking;
using ConsolesForever.Core;

namespace ArcTwilightForest.Progression;

internal static class BoxPackets
{
    internal static void Write(PacketByteBuf buffer, BoundingBox box) => buffer.WriteInt(box.X0).WriteInt(box.Z0)
        .WriteShort((short)box.Y0).WriteShort((short)(box.X1 - box.X0)).WriteShort((short)(box.Y1 - box.Y0))
        .WriteShort((short)(box.Z1 - box.Z0));

    internal static BoundingBox Read(PacketByteBuf buffer)
    {
        int x = buffer.ReadInt();
        int z = buffer.ReadInt();
        int y = buffer.ReadShort();
        int width = buffer.ReadShort();
        int height = buffer.ReadShort();
        int depth = buffer.ReadShort();
        return new BoundingBox(x, y, z, x + width, y + height, z + depth);
    }
}
