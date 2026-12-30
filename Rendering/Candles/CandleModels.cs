using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ArcTwilightForest.Candles;
using ConsolesForever.Blocks.States;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering.Candles;

internal static class CandleModels
{
    private const string Folder = "block/candles/";
    private const string Art = TwilightForestMod.Id + ":block/";
    private const string ItemArt = TwilightForestMod.Id + ":item/";

    private static readonly Dictionary<string, string> s_models = MakeModels();

    internal static JsonValue Describe(Identifier id) =>
        id.GetNamespace() == TwilightForestMod.Id && s_models.TryGetValue(id.GetPath(), out string model)
            ? ModelLoadingContext.Parse(model)
            : null;

    internal static void Link(ModelLoadingContext context)
    {
        foreach (CandleColour colour in CandleColour.All)
            context.RegisterVariantProvider(colour.Candle, state => new ModelVariant(new Identifier(
                TwilightForestMod.Id, NameOf(colour, state.GetValue(CandleStackBlock.Candles),
                    state.GetValue(CandleBlock.Lit)))));
    }

    private static string NameOf(CandleColour colour, int count, bool isLit) =>
        Folder + ArtOf(colour, isLit) + "_" + (char)('0' + count);

    private static string ArtOf(CandleColour colour, bool isLit) => isLit ? colour.Name + "_lit" : colour.Name;

    private static Dictionary<string, string> MakeModels()
    {
        var models = new Dictionary<string, string>();
        foreach (CandleColour colour in CandleColour.All)
        {
            for (int count = 1; count <= CandleLayout.Most; ++count)
            {
                Add(models, colour, count, false);
                Add(models, colour, count, true);
            }

            models.Add("item/" + colour.Name,
                "{\"parent\":\"minecraft:item/generated\",\"textures\":{\"layer0\":\"" + ItemArt + colour.Name +
                "\"}}");
        }

        return models;
    }

    private static void Add(Dictionary<string, string> models, CandleColour colour, int count, bool isLit) =>
        models.Add(NameOf(colour, count, isLit),
            "{\"parent\":\"" + Art + "candle_stack_" + (char)('0' + count) + "\",\"textures\":{\"all\":\"" + Art +
            ArtOf(colour, isLit) + "\"}}");
}
