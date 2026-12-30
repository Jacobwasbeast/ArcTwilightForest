using System;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Scepters;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Scepters;

internal static class ShieldCount
{
    private const int MostShown = 10;
    private const int IconSize = 9;
    private const int IconStep = 8;
    private const int RowHeight = 10;

    private static readonly ResourceLocation s_icon = new(TwilightForestMod.Id, "gui/sprites/fortification_shield");

    internal static void Draw(HudDrawContext context, float tickDelta)
    {
        MultiplayerLocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || player.Abilities.Instabuild)
            return;
        int count = Math.Min(Fortification.GetCount(player), MostShown);
        if (count == 0)
            return;
        int y = context.StatusTop - RowHeight;
        if (player.GetAbsorptionAmount() > 0.0f)
            y -= RowHeight;
        if (player.GetArmorValue() > 0)
            y -= RowHeight;
        for (int i = 0; i < count; ++i)
            context.DrawTexture(s_icon, context.HotbarLeft + i * IconStep, y, IconSize, IconSize);
    }
}
