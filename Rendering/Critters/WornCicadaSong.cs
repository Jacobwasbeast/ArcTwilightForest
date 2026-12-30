using Arc.Api.Client.Event.Lifecycle;
using ArcTwilightForest.Critters;
using ArcTwilightForest.Sounds;
using ConsolesForever.Client;
using ConsolesForever.Client.Audio;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Critters;

internal static class WornCicadaSong
{
    private const int Interval = 20;
    private const int Odds = 8;

    private static int s_ticks;

    internal static void Register() => ClientTickEvents.EndClientTick.Register(Tick);

    private static void Tick(Minecraft client)
    {
        if (++s_ticks % Interval != 0)
            return;
        for (int i = 0; i < client.LocalPlayers.Length; ++i)
        {
            Level level = client.LocalPlayers[i]?.Level;
            if (level != null && !IsHeardBefore(client, level, i))
                Sing(client, level);
        }
    }

    private static bool IsHeardBefore(Minecraft client, Level level, int index)
    {
        for (int i = 0; i < index; ++i)
        {
            if (client.LocalPlayers[i]?.Level == level)
                return true;
        }

        return false;
    }

    private static void Sing(Minecraft client, Level level)
    {
        foreach (Player player in level.Players)
        {
            if (player.GetItemSlot(EquipmentSlot.Head).GetItem() is not BlockItem worn ||
                worn.Block != TwilightCritters.Cicada || level.Random.NextInt(Odds) != 0)
                continue;
            client.SoundEngine.Play(new FollowPlayerSoundInstance(player, TwilightSounds.CicadaSong, 1.0f, 1.0f,
                false));
        }
    }
}
