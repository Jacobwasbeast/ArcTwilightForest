using System.Collections.Generic;
using ArcTwilightForest.Woods;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Woods;

internal static class SignArt
{
    private static readonly Dictionary<string, ResourceLocation> s_hanging = new();

    internal static void Register()
    {
        foreach (WoodSet set in TwilightWoods.All)
        {
            string name = set.Species.Name;
            string id = TwilightRegistry.Id(name).ToString();
            SignRendererLocal.Textures[id] = new ResourceLocation(TwilightForestMod.Id, "entity/signs/" + name);
            s_hanging[id] = new ResourceLocation(TwilightForestMod.Id, "entity/signs/hanging/" + name);
        }
    }

    internal static bool IsOurs(Block block) => block is SignBlock sign && s_hanging.ContainsKey(sign.Wood);

    internal static ResourceLocation GetHanging(SignBlock sign) => s_hanging[sign.Wood];
}
