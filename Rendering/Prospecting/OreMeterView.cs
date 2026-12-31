using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Prospecting;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Network;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Rendering.Prospecting;

internal static class OreMeterView
{
    private const string LoadingKey = "misc.twilightforest.ore_meter_loading";
    private const string ActivePredicate = "active";
    private const int Edge = 8;
    private const int Pad = 4;
    private const int LoadingHeight = 16;
    private const int TicksPerDot = 5;
    private const int BlinkTicks = 5;
    private const int SteadyTicks = 15;
    private const int Shade = unchecked((int)0x9b000000);
    private const int White = 0xffffff;

    private static readonly string[] s_dots = { ".", "..", "..." };
    private static readonly OreTable[] s_tables = new OreTable[GameNetworkManager.MaxLocalPlayers];

    internal static void Register()
    {
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, TwilightRegistry.Id("ore_meter"), Draw);
        ItemModelRegistry.RegisterPredicate(TwilightProspecting.OreMeter, TwilightRegistry.Id(ActivePredicate),
            (stack, level, holder) => IsLit(stack) ? 1.0f : 0.0f);
    }

    internal static bool IsShown(LocalPlayer player) =>
        FindMeter(player) is { } meter && (OreMeterData.IsScanning(meter) || OreMeterData.GetResult(meter) != null);

    private static bool IsLit(ItemInstance meter)
    {
        if (!OreMeterData.IsScanning(meter))
            return OreMeterData.GetResult(meter) != null;
        long left = OreMeterData.GetScanEnd(meter) - Minecraft.GetInstance().Level.GetGameTime();
        return left >= SteadyTicks && left % BlinkTicks < BlinkTicks / 2;
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        MultiplayerLocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || FindMeter(player) is not { } meter)
            return;
        if (OreMeterData.IsScanning(meter))
        {
            DrawLoading(context, player.Level.GetGameTime());
            return;
        }

        CompoundTag result = OreMeterData.GetResult(meter);
        if (result == null)
            return;
        OreTable table = s_tables[context.PlayerId];
        if (table == null || table.Source != result)
            s_tables[context.PlayerId] = table = new OreTable(result);
        table.Draw(context, Edge, Edge);
    }

    private static void DrawLoading(HudDrawContext context, long time)
    {
        string text = L10N.GetString(LoadingKey);
        int width = context.GetTextWidth(text);
        context.Fill(Edge, Edge, Edge + width + context.GetTextWidth(s_dots[^1]) + Pad * 2, Edge + LoadingHeight,
            Shade);
        context.DrawText(text, Edge + Pad, Edge + Pad, White, false);
        context.DrawText(s_dots[time / TicksPerDot % s_dots.Length], Edge + Pad + width, Edge + Pad, White, false);
    }

    private static ItemInstance FindMeter(LocalPlayer player)
    {
        if (player.GetMainHandItem().GetItem() is OreMeterItem)
            return player.GetMainHandItem();
        return player.GetOffhandItem().GetItem() is OreMeterItem ? player.GetOffhandItem() : null;
    }
}
