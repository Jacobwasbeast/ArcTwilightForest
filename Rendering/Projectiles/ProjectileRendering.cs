using Arc.Api.Client.Rendering;
using ArcTwilightForest.Annihilation;
using ArcTwilightForest.Bows;
using ArcTwilightForest.Projectiles;
using ArcTwilightForest.Rendering.Annihilation;
using ArcTwilightForest.Sliders;

namespace ArcTwilightForest.Rendering.Projectiles;

internal static class ProjectileRendering
{
    internal static void Register()
    {
        EntityRendererRegistry renderers = EntityRendererRegistry.Instance;
        renderers.Register(TwilightBows.SeekerArrowType, (dispatcher, context) => new PlainArrowRenderer(dispatcher));
        renderers.Register(TwilightBows.IceArrowType, (dispatcher, context) => new PlainArrowRenderer(dispatcher));
        renderers.Register(TwilightProjectiles.IceBombType,
            (dispatcher, context) => new IceBombRenderer(dispatcher, context.GetItemRenderer()));
        renderers.Register(TwilightProjectiles.MoonwormType,
            (dispatcher, context) => new MoonwormShotRenderer(dispatcher));
        renderers.Register(TwilightProjectiles.SpikedBallType,
            (dispatcher, context) => new SpikedBallRenderer(dispatcher));
        renderers.Register(TwilightAnnihilation.CubeType,
            (dispatcher, context) => new CubeRenderer(dispatcher, 1.0f, AnnihilationCube.Width / 2.0f));
        renderers.Register(TwilightSliders.TrapType, (dispatcher, context) => new SlidingTrapRenderer(dispatcher));
    }
}
