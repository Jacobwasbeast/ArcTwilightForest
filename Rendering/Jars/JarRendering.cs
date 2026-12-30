using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcTwilightForest.Jars;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcTwilightForest.Rendering.Jars;

internal static class JarRendering
{
    internal static void Register()
    {
        ModelLoadingRegistry.Register(JarParts.Load);
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(TwilightJars.JarType, dispatcher => new JarRenderer());
        renderers.Register(TwilightJars.MasonJarType, dispatcher => new JarRenderer());
        DrawnItems.Register(TwilightJars.MasonJar, Render);
        DrawnItems.Register(TwilightJars.FireflyJar, Render);
        DrawnItems.Register(TwilightJars.CicadaJar, Render);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType transform,
        float alpha, bool leftHand)
    {
        JarParts.Draw(JarContents.GetLid(stack));
        JarParts.DrawContents(JarContents.GetStored(stack), holder, 0.0f);
    }
}
