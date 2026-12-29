using System.Text;
using Arc.Api.Client.Models;
using Arc.Api.Resource;
using Arc.Api.Util;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class TwilightModels
{
    private const string Loader = "loader";
    private const string Composite = "neoforge:composite";
    private const string ItemLayers = "neoforge:item_layers";

    internal static void Register() => ModelLoadingRegistry.Register(Load);

    private static void Load(ModelLoadingContext context)
    {
        context.RegisterResourceProvider(id => Read(context, id));
        context.ModifyAfterBake((variant, atlas, model) => Light(context, variant.Id, model));
    }

    private static JavaBakedModel Light(ModelLoadingContext context, Identifier id, JavaBakedModel model)
    {
        if (id.GetNamespace() == TwilightForestMod.Id)
            FaceLights.Apply(context, id, model.Quads);
        return model;
    }

    private static JsonValue Read(ModelLoadingContext context, Identifier id)
    {
        if (id.GetNamespace() != TwilightForestMod.Id)
            return null;
        var file = new Identifier(id.GetNamespace(), "models/" + id.GetPath() + ".json");
        if (!context.Resources.ContainsResource(file))
            return null;
        Resource resource = context.Resources.GetResource(file);
        JsonValue model = ModelLoadingContext.Parse(Encoding.UTF8.GetString(resource.GetBytes()));
        RenamedParents.Apply(model);
        if (!model.Members.TryGetValue(Loader, out JsonValue loader))
            return model;
        switch (loader.Text)
        {
            case Composite:
                return CompositeModel.Flatten(context, model);
            case ItemLayers:
                model.Members.Remove(Loader);
                return model;
            default:
                return model;
        }
    }
}
