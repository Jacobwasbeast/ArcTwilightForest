using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class FaceLights
{
    private static readonly string[] s_sides = { "down", "up", "north", "south", "west", "east" };

    internal static void Apply(ModelLoadingContext context, Identifier id, List<JavaModelQuad> quads)
    {
        JsonValue elements = null;
        for (JsonValue model = context.LoadModel(id);
             model != null && !model.Members.TryGetValue("elements", out elements);
             model = CompositeModel.LoadParent(context, model))
        {
        }

        if (elements == null)
            return;
        var lights = new List<int>(quads.Count);
        foreach (JsonValue element in elements.Items)
        {
            JsonValue faces = element.Members["faces"];
            foreach (string side in s_sides)
            {
                if (faces.Members.TryGetValue(side, out JsonValue face))
                    lights.Add(ReadLight(face));
            }
        }

        if (lights.Count != quads.Count)
            return;
        for (int i = 0; i < lights.Count; ++i)
            quads[i].Emission = lights[i];
    }

    private static int ReadLight(JsonValue face)
    {
        return face.Members.TryGetValue("neoforge_data", out JsonValue data)
               && data.Members.TryGetValue("block_light", out JsonValue light)
            ? int.Parse(light.Text, CultureInfo.InvariantCulture)
            : 0;
    }
}
