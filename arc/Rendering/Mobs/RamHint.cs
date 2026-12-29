using Arc.Api.Client.Rendering;
using ArcTwilightForest.Mobs.Animals;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Mobs;

internal static class RamHint
{
    private const int Size = 7;
    private const int Lift = 11;
    private const int Shift = 3;

    private static readonly ResourceLocation s_given = new(TwilightForestMod.Id, "gui/sprites/questing_ram_check");
    private static readonly ResourceLocation s_missing = new(TwilightForestMod.Id, "gui/sprites/questing_ram_x");

    internal static void Draw(HudDrawContext context, float tickDelta)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        MultiplayerLocalPlayer player = minecraft.LocalPlayers[context.PlayerId];
        if (player == null || minecraft.HitResult?.Entity is not QuestRam ram)
            return;
        int colour = RamQuest.FindColour(player.GetMainHandItem());
        if (colour < 0)
            return;
        context.DrawTexture(ram.HasColour(colour) ? s_given : s_missing, (context.ScaledWidth - 1) / 2 - Shift,
            (context.ScaledHeight - 1) / 2 - Lift, Size, Size);
    }
}
