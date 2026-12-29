using Arc.Api.Client.Rendering;
using ArcTwilightForest.Bows;
using ArcTwilightForest.Projectiles;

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
    }
}
