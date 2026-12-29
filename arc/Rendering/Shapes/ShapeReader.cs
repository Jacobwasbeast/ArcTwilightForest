using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Resource;
using ArcTwilightForest;
using ConsolesForever.Client.Models;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering.Shapes;

internal static class ShapeReader
{
    internal static Dictionary<string, ModelPart> Read(string name, Model model)
    {
        IResourceManager files = ResourceManagerHelper.Get(ResourceType.ClientResources).GetResourceManager();
        JsonValue shape = TwilightData.Read(files, TwilightRegistry.Id("shapes/" + name + ".json"));
        JsonValue texture = shape.Members["texture"];
        model.TexWidth = Whole(texture.Items[0]);
        model.TexHeight = Whole(texture.Items[1]);
        return ReadParts(shape.Members["parts"], model);
    }

    private static Dictionary<string, ModelPart> ReadParts(JsonValue json, Model model)
    {
        var parts = new Dictionary<string, ModelPart>();
        foreach (KeyValuePair<string, JsonValue> member in json.Members)
            parts.Add(member.Key, ReadPart(member.Value, model));
        return parts;
    }

    private static ModelPart ReadPart(JsonValue json, Model model)
    {
        var part = new ModelPart(model);
        part.SetTexSize(model.TexWidth, model.TexHeight);
        if (json.Members.TryGetValue("at", out JsonValue at))
            part.SetPos(Number(at.Items[0]), Number(at.Items[1]), Number(at.Items[2]));
        if (json.Members.TryGetValue("turn", out JsonValue turn))
        {
            part.XRot = Number(turn.Items[0]);
            part.YRot = Number(turn.Items[1]);
            part.ZRot = Number(turn.Items[2]);
        }

        if (json.Members.TryGetValue("boxes", out JsonValue boxes))
        {
            foreach (JsonValue box in boxes.Items)
                AddBox(part, box);
        }

        if (json.Members.TryGetValue("parts", out JsonValue children))
        {
            foreach (KeyValuePair<string, ModelPart> child in ReadParts(children, model))
            {
                child.Value.Name = child.Key;
                part.AddChild(child.Value);
            }
        }

        return part;
    }

    private static void AddBox(ModelPart part, JsonValue json)
    {
        JsonValue corner = json.Members["from"];
        JsonValue size = json.Members["size"];
        JsonValue texture = json.Members["uv"];
        part.TexOffs(Whole(texture.Items[0]), Whole(texture.Items[1]));
        part.Mirrored = json.Members.ContainsKey("mirror");
        json.Members.TryGetValue("grow", out JsonValue grow);
        bool isUneven = grow is { Items.Count: > 0 };
        float width = grow == null ? 0.0f : Number(isUneven ? grow.Items[0] : grow);
        float height = isUneven ? Number(grow.Items[1]) : width;
        float depth = isUneven ? Number(grow.Items[2]) : width;
        part.AddBox(Number(corner.Items[0]), Number(corner.Items[1]), Number(corner.Items[2]), Whole(size.Items[0]),
            Whole(size.Items[1]), Whole(size.Items[2]), width, height, depth);
    }

    private static float Number(JsonValue json) => float.Parse(json.Text, CultureInfo.InvariantCulture);

    private static int Whole(JsonValue json) => int.Parse(json.Text, CultureInfo.InvariantCulture);
}
