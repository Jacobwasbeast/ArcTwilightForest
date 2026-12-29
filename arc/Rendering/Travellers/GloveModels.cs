using System;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Entities;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Travellers;

internal sealed class GloveModels
{
    private readonly Lazy<VestModel> _wide;
    private readonly Lazy<VestModel> _slim;

    internal GloveModels(bool hasVest)
    {
        _wide = new Lazy<VestModel>(() => new VestModel(hasVest, true, false));
        _slim = new Lazy<VestModel>(() => new VestModel(hasVest, true, true));
    }

    internal VestModel Find(LivingEntity wearer) => IsSlim(wearer) ? _slim.Value : _wide.Value;

    private static bool IsSlim(LivingEntity wearer) =>
        wearer is AbstractClientPlayer player &&
        (PlayerModelType)player.GetModelName() == PlayerModelType.Slim64;
}
