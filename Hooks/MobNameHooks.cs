using Arc;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Network.Packets.Clientbound;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(ClientboundChatPacket))]
public static class MobNameHooks
{
    [Inject("GetMobCustomName", At.Return)]
    public static void NameForestMob(ClientboundChatPacket self, Level level, ref CallbackInfo ci, ref string result)
    {
        if (result.Length == 0 && level.GetEntity(self.Ints[^1]) is { } mob)
            result = MinecraftApp.Instance.GetEntityName(mob.GetType(), -1);
    }
}
