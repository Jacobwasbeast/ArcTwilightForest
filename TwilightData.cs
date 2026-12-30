using System;
using System.Text;
using Arc.Api.Resource;
using Arc.Api.Util;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest;

internal static class TwilightData
{
    internal static JsonValue Read(IResourceManager files, Identifier id)
    {
        var json = new JsonValue();
        if (!Json.JsonParse(Encoding.UTF8.GetString(files.GetResource(id).GetBytes()), json))
            throw new FormatException("Unreadable file " + id);
        return json;
    }
}
