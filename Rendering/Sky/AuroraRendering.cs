using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Terrain;
using ConsolesForever.Client;
using ConsolesForever.Entities.Players;
using ConsolesForever.Network;

namespace ArcTwilightForest.Rendering.Sky;

internal static class AuroraRendering
{
    private static readonly AuroraVeil[] s_veils = new AuroraVeil[GameNetworkManager.MaxLocalPlayers];

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(Tick);
        WorldRenderEvents.AfterTranslucent.Register(context => s_veils[context.PlayerId]?.Render(context));
    }

    private static void Tick(Minecraft client)
    {
        for (int i = 0; i < s_veils.Length; ++i)
        {
            Player player = client.LocalPlayers[i];
            if (player?.Level?.Dimension is TwilightDimension)
                (s_veils[i] ??= new AuroraVeil()).Tick(player);
            else
                s_veils[i]?.Hide();
        }
    }
}
