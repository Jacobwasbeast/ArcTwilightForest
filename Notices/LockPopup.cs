using System;
using System.Collections.Generic;
using Arc.Api.Client.Event.Lifecycle;
using ArcTwilightForest.Feats;
using ArcTwilightForest.Progression;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Network;
using ConsolesForever.Stats;

namespace ArcTwilightForest.Notices;

internal static class LockPopup
{
    private const string Title = "misc.twilightforest.biome_locked";
    private const int Interval = 5;
    private const int Patience = 60;

    private static readonly int[] s_waits = MakeWaits();
    private static readonly Dictionary<BiomeLock, Achievement> s_notices = new();

    internal static void Register() => ClientTickEvents.EndClientTick.Register(Tick);

    internal static Achievement FindKey(Achievement notice)
    {
        foreach (KeyValuePair<BiomeLock, Achievement> entry in s_notices)
        {
            if (entry.Value == notice)
                return entry.Key.Key.Achievement;
        }

        return notice;
    }

    private static int[] MakeWaits()
    {
        var waits = new int[GameNetworkManager.MaxLocalPlayers];
        Array.Fill(waits, Patience);
        return waits;
    }

    private static void Tick(Minecraft client)
    {
        for (int i = 0; i < s_waits.Length; ++i)
        {
            if (client.LocalPlayers[i] is { Level: not null } player && player.TickCount % Interval == 0 &&
                ProgressionRule.Binds(player))
                Watch(i, BiomeLock.Find(player.Level, new BlockPos(player), player));
        }
    }

    private static void Watch(int pad, BiomeLock found)
    {
        if (found == null)
        {
            if (s_waits[pad] <= 0)
                s_waits[pad] = Patience;
            return;
        }

        if (s_waits[pad] > 0 && --s_waits[pad] == 0)
            ConsoleUIController.Instance.SetAchievementUnlocked(pad, GetNotice(found));
    }

    private static Achievement GetNotice(BiomeLock found)
    {
        if (!s_notices.TryGetValue(found, out Achievement notice))
            s_notices.Add(found, notice = new Achievement(new ItemInstance(FeatPage.FindItem(found.Icon)))
                { Title = Title, Description = Title });
        return notice;
    }
}
