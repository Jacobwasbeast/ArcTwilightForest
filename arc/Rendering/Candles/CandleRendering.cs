using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Candles;
using ArcTwilightForest.Rendering.Drawing;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Candles;

internal static class CandleRendering
{
    private const float HalfTurn = 180.0f;
    private const float CandleLift = 0.5f;
    private const int NoCracks = -1;

    private static readonly DrawnModel s_candelabra = new("block/candelabra");

    internal static void Register()
    {
        ModelLoadingRegistry.Register(s_candelabra.Request);
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(TwilightCandles.OminousType, dispatcher => new OminousCandleRenderer());
        renderers.Register(TwilightCandles.CandelabraType, dispatcher => new CandelabraRenderer());
        renderers.Register(TwilightCandles.SkullType, dispatcher => new SkullCandleRenderer());
        DrawnItems.Register(TwilightCandles.Candelabra,
            (renderer, stack, holder, transform, alpha, leftHand) => DrawCandelabra(stack));
        foreach (SkullKind kind in SkullKind.All)
            DrawnItems.Register(kind.Item, kind.Name,
                (renderer, stack, holder, transform, alpha, leftHand) => DrawSkull(kind, stack));
    }

    private static void DrawCandelabra(ItemInstance stack)
    {
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        s_candelabra.Draw();
        CandleColour[] candles = CandelabraCandles.Of(stack);
        for (int place = 0; place < candles.Length; ++place)
            CandelabraRenderer.Draw(candles[place], false, 0.0, 0.0, 0.0, false, Direction.South, place);
    }

    private static void DrawSkull(SkullKind kind, ItemInstance stack)
    {
        SkullBlockRenderer.Instance.RenderSkull(0.0f, 0.0f, 0.0f, Direction.UP, HalfTurn, 0.0f, kind.Type, NoCracks,
            0.0f, true);
        DrawnCandles.Draw(SkullCandles.GetColour(stack), SkullCandles.GetCount(stack), false, 0.0f, CandleLift, 0.0f);
    }
}
