using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Gear;
using ConsolesForever.Items;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class ZoomedIcons
{
    private const string HeldPredicate = TwilightForestMod.Id + ":held";
    private const string HeldSuffix = "_held";
    private const string FlatDisplay = "\"display\":{\"gui\":{\"scale\":[1,1,1]},\"ground\":{\"scale\":[1,1,1]}}";

    internal static void Register()
    {
        Register(TwilightGear.GiantSword);
        Register(TwilightGear.GiantPickaxe);
    }

    internal static JsonValue Describe(Identifier id, JsonValue model)
    {
        JsonValue menu = model.Members["perspectives"].Members["gui"];
        JsonValue views = ModelLoadingContext.Parse("{" + FlatDisplay + ",\"overrides\":[{\"predicate\":{\"" +
                                                    HeldPredicate + "\":1},\"model\":\"" + id + HeldSuffix + "\"}]}");
        foreach (KeyValuePair<string, JsonValue> member in views.Members)
            menu.Members[member.Key] = member.Value;
        return menu;
    }

    private static void Register(Item item)
    {
        ItemModelRegistry.RegisterPredicate(item, new Identifier(HeldPredicate),
            (stack, level, holder) => holder == null ? 0.0f : 1.0f);
    }
}
