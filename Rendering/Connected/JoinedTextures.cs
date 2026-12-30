using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Arc.Api.Client.Models;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering.Connected;

internal static class JoinedTextures
{
    private const string Base = "base_texture";
    private const string Overlay = "overlay_texture";
    private static readonly string[] s_sides = { "down", "up", "north", "south", "west", "east" };
    private static readonly Dictionary<string, JoinedStyle> s_styles = new();

    internal static JsonValue Describe(string path, JsonValue model)
    {
        SortedDictionary<string, JsonValue> textures = model.Members["textures"].Members;
        var names = new List<string>();
        foreach (JsonValue name in model.Members["connectable_blocks"].Items)
            names.Add(name.Text);
        bool hasBase = textures.ContainsKey(Base);
        model.Members.TryGetValue("connected_texture", out JsonValue overlay);
        var style = new JoinedStyle(textures["overlay_connected"].Text, names, hasBase,
            ReadNumber(overlay, "tint_index", -1), ReadNumber(overlay, "emissivity", 0));
        s_styles[path] = style;
        string plain = textures[Overlay].Text;
        string particle = textures.TryGetValue("particle", out JsonValue own) ? own.Text : plain;
        var text = new StringBuilder("{\"parent\":\"minecraft:block/block\",\"textures\":{\"particle\":\"");
        text.Append(particle).Append("\",\"overlay\":\"").Append(plain).Append('"');
        if (hasBase)
            text.Append(",\"base\":\"").Append(textures[Base].Text).Append('"');
        text.Append("},\"elements\":[");
        if (hasBase)
        {
            AppendCube(text, "#base", "");
            text.Append(',');
        }

        AppendCube(text, "#overlay", string.Create(CultureInfo.InvariantCulture,
            $",\"tintindex\":{style.Tint},\"neoforge_data\":{{\"block_light\":{style.Emission}}}"));
        return ModelLoadingContext.Parse(text.Append("]}").ToString());
    }

    internal static JsonValue DescribeCarpet(Identifier id, JsonValue model)
    {
        model.Members.Remove("loader");
        s_styles[id.GetPath()] = new JoinedStyle(model.Members["textures"].Members["wool_ctm"].Text,
            new List<string> { id.GetNamespace() + ":" + id.GetPath()["block/".Length..] }, false, -1, 0, true);
        return model;
    }

    internal static JavaBakedModel Join(string path, IIconRegister atlas, JavaBakedModel model)
    {
        return s_styles.TryGetValue(path, out JoinedStyle style)
            ? new JoinedModel(model, style, atlas.RegisterIcon(style.JoinedTexture))
            : model;
    }

    private static void AppendCube(StringBuilder text, string texture, string extra)
    {
        text.Append("{\"from\":[0,0,0],\"to\":[16,16,16],\"faces\":{");
        for (int i = 0; i < s_sides.Length; ++i)
        {
            text.Append(i == 0 ? "\"" : ",\"").Append(s_sides[i]).Append("\":{\"texture\":\"").Append(texture)
                .Append("\",\"cullface\":\"").Append(s_sides[i]).Append('"').Append(extra).Append('}');
        }

        text.Append("}}");
    }

    private static int ReadNumber(JsonValue from, string name, int fallback)
    {
        return from != null && from.Members.TryGetValue(name, out JsonValue number)
            ? int.Parse(number.Text, CultureInfo.InvariantCulture)
            : fallback;
    }
}
