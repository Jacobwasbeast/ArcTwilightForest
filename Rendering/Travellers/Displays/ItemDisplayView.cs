using System;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Rendering.Drawing;
using ArcTwilightForest.Rendering.Prospecting;
using ArcTwilightForest.Travellers.Storage;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Network;

namespace ArcTwilightForest.Rendering.Travellers.Displays;

internal sealed class ItemDisplayView
{
    private const string Paper = "minecraft:textures/map/map_background.png";
    private const int Edge = 4;
    private const int MapSize = 100;
    private const int MapRoom = 102;
    private const float MapInset = 4.75f;
    private const float MapScale = 0.7075f;

    private static readonly ResourceLocation s_paper = new(Paper);
    private static readonly ItemDisplayView[] s_views =
        new ItemDisplayView[GameNetworkManager.MaxLocalPlayers];

    private readonly DisplayLine[] _lines = { new CompassLine(), new ClockLine(), new MoonLine() };

    internal static void Register() =>
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, TwilightRegistry.Id("item_display"), Draw);

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player != null && !OreMeterView.IsShown(player) && DisplayContents.Find(player) is { } contents)
            (s_views[context.PlayerId] ??= new ItemDisplayView()).Draw(context, player, contents);
    }

    private void Draw(HudDrawContext context, LocalPlayer player, DisplayContents contents)
    {
        MapItemSavedData map = FindMap(contents.ActiveMap, player.Level);
        int width = map == null ? 0 : MapSize;
        int bottom = map == null ? Edge : Edge + MapRoom;
        for (int i = 0; i < _lines.Length; ++i)
        {
            if (!contents.Has(DisplayCase.Compass + i))
                continue;
            width = Math.Max(width, _lines[i].Measure(context, player));
            bottom += DisplayLine.Height;
        }

        HudFit.Begin(context, Edge + width, bottom);
        int middle = Edge + width / 2;
        int top = Edge;
        if (map != null)
        {
            DrawMap(context, map, player, middle - MapSize / 2, top);
            top += MapRoom;
        }

        for (int i = 0; i < _lines.Length; ++i)
        {
            if (!contents.Has(DisplayCase.Compass + i))
                continue;
            _lines[i].Draw(context, player, middle, top);
            top += DisplayLine.Height;
        }

        HudFit.End();
    }

    private static MapItemSavedData FindMap(ItemInstance map, Level level) =>
        map.GetItem() is MapItem item ? item.GetSavedData(map, level) : null;

    private static void DrawMap(HudDrawContext context, MapItemSavedData map, LocalPlayer player, int left, int top)
    {
        context.DrawTexture(s_paper, left, top, MapSize, MapSize);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(left + MapInset, top + MapInset, 0.0f);
        GlStateManager.Scalef(MapScale, MapScale, 1.0f);
        Minecraft.GetInstance().GameRenderer.MapRenderer.Render(map, player);
        GlStateManager.PopMatrix();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }
}
