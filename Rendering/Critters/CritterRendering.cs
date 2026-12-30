using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Critters;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Critters;

internal static class CritterRendering
{
    private static readonly Random s_random = new();
    private static readonly BugTurn s_turn = new();
    private static readonly FireflyGlow s_glow = new();
    private static readonly WormCrawl s_crawl = new();

    internal static void Register()
    {
        var firefly = new FireflyModel();
        var cicada = new CicadaModel();
        var moonworm = new MoonwormModel();
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(TwilightCritters.FireflyType, dispatcher => new FireflyRenderer(firefly));
        renderers.Register(TwilightCritters.CicadaType, dispatcher => new CicadaRenderer(cicada));
        renderers.Register(TwilightCritters.MoonwormType, dispatcher => new MoonwormRenderer(moonworm));
        DrawnItems.Register(TwilightCritters.Firefly,
            (renderer, stack, holder, transform, alpha, leftHand) =>
            {
                BeginItem(firefly, s_turn.Degrees);
                firefly.Draw(s_glow, holder, true);
                EndItem();
            });
        DrawnItems.Register(TwilightCritters.Cicada,
            (renderer, stack, holder, transform, alpha, leftHand) =>
            {
                BeginItem(cicada, s_turn.Degrees);
                cicada.Draw(true);
                EndItem();
            });
        DrawnItems.Register(TwilightCritters.Moonworm,
            (renderer, stack, holder, transform, alpha, leftHand) =>
            {
                BeginItem(moonworm, s_crawl.Degrees);
                moonworm.Draw(s_crawl, Minecraft.GetInstance().Timer.RenderPartialTicks, true);
                EndItem();
            });
        ClientTickEvents.EndClientTick.Register(client => Tick());
    }

    private static void Tick()
    {
        s_turn.Tick(s_random);
        s_glow.Tick(s_random);
        s_crawl.Tick(s_random);
    }

    private static void BeginItem(CritterModel model, int turn)
    {
        CritterPose.EnterItem(turn);
        Minecraft.GetInstance().Textures.BindTexture(model.Texture);
    }

    private static void EndItem()
    {
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        GlStateManager.PopMatrix();
    }
}
