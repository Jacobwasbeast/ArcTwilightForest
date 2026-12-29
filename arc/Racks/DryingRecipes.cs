using System;
using System.Collections.Generic;
using Arc.Api.Resource;
using Arc.Api.Util;
using ConsolesForever.Items;

namespace ArcTwilightForest.Racks;

internal sealed class DryingRecipes : ISimpleSynchronousResourceReloadListener
{
    private const string Folder = "drying";
    private const string Extension = ".json";

    private static DryingRecipe[] s_all = Array.Empty<DryingRecipe>();

    public Identifier GetArcId() => TwilightRegistry.Id(Folder);

    public void Apply(IResourceManager manager)
    {
        List<Identifier> files = manager.FindResources(Folder,
            name => name.EndsWith(Extension, StringComparison.Ordinal));
        var recipes = new DryingRecipe[files.Count];
        for (int i = 0; i < recipes.Length; ++i)
            recipes[i] = new DryingRecipe(TwilightData.Read(manager, files[i]));
        s_all = recipes;
    }

    internal static DryingRecipe Find(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return null;
        foreach (DryingRecipe recipe in s_all)
            if (recipe.Matches(stack))
                return recipe;
        return null;
    }
}
