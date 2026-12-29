using System;
using ArcTwilightForest.Mobs;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Mobs;

internal sealed class MobTextures
{
    private readonly ResourceLocation[] _textures;

    internal MobTextures(string name)
    {
        _textures = new[] { Find(name) };
    }

    internal MobTextures(string name, VariantNames variants)
    {
        _textures = Array.ConvertAll(variants.Names, variant => Find(name + variant));
    }

    internal static ResourceLocation Find(string name) => new(TwilightForestMod.Id, "entity/" + name);

    internal ResourceLocation Get(Entity entity) => _textures[entity is IVariedMob mob ? mob.Variant : 0];
}
