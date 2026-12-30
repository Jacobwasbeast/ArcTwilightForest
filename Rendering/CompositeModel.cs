using System.Collections.Generic;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class CompositeModel
{
    private const string Children = "children";
    private const string Elements = "elements";
    private const string Textures = "textures";
    private const string Parent = "parent";

    internal static JsonValue Flatten(ModelLoadingContext context, JsonValue model)
    {
        var flat = new JsonValue { Type = JsonValueType.Object };
        foreach (KeyValuePair<string, JsonValue> member in model.Members)
        {
            if (member.Key is not (Children or Textures or "loader"))
                flat.Members.Add(member.Key, member.Value);
        }

        JsonValue textures = model.Members.TryGetValue(Textures, out JsonValue own)
            ? own
            : new JsonValue { Type = JsonValueType.Object };
        var elements = new JsonValue { Type = JsonValueType.Array };
        foreach (KeyValuePair<string, JsonValue> child in model.Members[Children].Members)
            Append(context, child.Key + "_", child.Value, textures, elements);
        flat.Members[Textures] = textures;
        flat.Members[Elements] = elements;
        return flat;
    }

    private static void Append(ModelLoadingContext context, string prefix, JsonValue child, JsonValue textures,
        JsonValue elements)
    {
        JsonValue shapes = null;
        for (JsonValue part = child; part != null; part = LoadParent(context, part))
        {
            if (part.Members.TryGetValue(Textures, out JsonValue named))
            {
                foreach (KeyValuePair<string, JsonValue> texture in named.Members)
                    textures.Members.TryAdd(prefix + texture.Key, Rename(prefix, texture.Value));
            }

            if (shapes == null)
                part.Members.TryGetValue(Elements, out shapes);
        }

        if (shapes == null)
            return;
        foreach (JsonValue shape in shapes.Items)
        {
            foreach (JsonValue face in shape.Members["faces"].Members.Values)
                face.Members["texture"] = Rename(prefix, face.Members["texture"]);
            elements.Items.Add(shape);
        }
    }

    internal static JsonValue LoadParent(ModelLoadingContext context, JsonValue model)
    {
        return model.Members.TryGetValue(Parent, out JsonValue parent)
            ? context.LoadModel(new Identifier(parent.Text))
            : null;
    }

    private static JsonValue Rename(string prefix, JsonValue texture)
    {
        return texture.Text.StartsWith('#')
            ? new JsonValue { Type = JsonValueType.String, Text = "#" + prefix + texture.Text.Substring(1) }
            : texture;
    }
}
