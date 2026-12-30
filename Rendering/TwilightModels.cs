using System;
using System.Collections.Generic;
using System.Text;
using Arc.Api.Client.Models;
using Arc.Api.Resource;
using Arc.Api.Util;
using ArcTwilightForest.Rendering.Aurora;
using ArcTwilightForest.Rendering.Candles;
using ArcTwilightForest.Rendering.Connected;
using ArcTwilightForest.Rendering.Threads;
using ArcTwilightForest.Trees;
using ConsolesForever.Blocks;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Util.Io;

namespace ArcTwilightForest.Rendering;

internal static class TwilightModels
{
    private const string Loader = "loader";
    private const string Composite = "neoforge:composite";
    private const string ItemLayers = "neoforge:item_layers";
    private const string Patch = "twilightforest:patch";
    private const string Joined = "twilightforest:connected_texture_block";
    private const string Noise = "twilightforest:noise_varying";
    private const string ForceField = "twilightforest:force_field";
    private const string Giant = "twilightforest:giant_block";
    private const string PerView = "neoforge:separate_transforms";
    private const string Carpet = "twilightforest:royal_rags";
    private const string Travellers = "twilightforest:travellers_gear";
    private const string MossPatch = "block/moss_patch";
    private const string CloverPatch = "block/clover_patch";

    internal static void Register() => ModelLoadingRegistry.Register(Load);

    private static void Load(ModelLoadingContext context)
    {
        context.RegisterResourceProvider(CandleModels.Describe);
        context.RegisterResourceProvider(id => Read(context, id));
        CandleModels.Link(context);
        UseOneModel(context, TwilightTrees.TimeLeaves, "time_leaves");
        UseOneModel(context, TwilightTrees.TransformationLeaves, "transformation_leaves");
        UseOneModel(context, TwilightTrees.MiningLeaves, "mining_leaves");
        UseOneModel(context, TwilightTrees.SortingLeaves, "sorting_leaves");
        context.ModifyAfterBake((variant, atlas, model) => Light(context, variant.Id, model));
        context.ModifyAfterBake((variant, atlas, model) => Shape(variant.Id, atlas, model));
        context.ModifyAfterBake((variant, atlas, model) => Stack(context, variant.Id, atlas, model));
        context.ModifyAfterBake((variant, atlas, model) => ForceFieldModel.Link(context, variant.Id, model));
    }

    private static void UseOneModel(ModelLoadingContext context, Block block, string name)
    {
        var model = new ModelVariant(new Identifier(TwilightForestMod.Id, "block/" + name));
        context.RegisterVariantProvider(block, state => model);
    }

    private static JavaBakedModel Light(ModelLoadingContext context, Identifier id, JavaBakedModel model)
    {
        if (id.GetNamespace() == TwilightForestMod.Id)
            FaceLights.Apply(context, id, model.Quads);
        return model;
    }

    private static JavaBakedModel Shape(Identifier id, IIconRegister atlas, JavaBakedModel model)
    {
        if (id.GetNamespace() != TwilightForestMod.Id)
            return model;
        return id.GetPath() switch
        {
            MossPatch => new PatchModel(model, true),
            CloverPatch => new PatchModel(model, false),
            DebrisModel.Id => new DebrisModel(model, atlas),
            RedThreadModel.Id => new RedThreadModel(model, atlas),
            NoiseModel.Id => new NoiseModel(model, atlas),
            { } path when path.StartsWith(GiantModel.Prefix, StringComparison.Ordinal) => new GiantModel(model),
            _ => JoinedTextures.Join(id.GetPath(), atlas, model)
        };
    }

    private static JavaBakedModel Stack(ModelLoadingContext context, Identifier id, IIconRegister atlas,
        JavaBakedModel model) =>
        id.GetNamespace() == TwilightForestMod.Id &&
        id.GetPath().StartsWith(TravellersIcon.Prefix, StringComparison.Ordinal)
            ? TravellersIcon.Wrap(context, atlas, model, id.GetPath())
            : model;

    private static JsonValue Read(ModelLoadingContext context, Identifier id)
    {
        if (id.GetNamespace() != TwilightForestMod.Id)
            return null;
        var file = new Identifier(id.GetNamespace(), "models/" + id.GetPath() + ".json");
        if (!context.Resources.ContainsResource(file))
            return null;
        Resource resource = context.Resources.GetResource(file);
        JsonValue model = ModelLoadingContext.Parse(Encoding.UTF8.GetString(resource.GetBytes()));
        RenamedArt.Apply(model);
        if (!model.Members.TryGetValue(Loader, out JsonValue loader))
            return model;
        switch (loader.Text)
        {
            case Composite:
                return CompositeModel.Flatten(context, model);
            case ItemLayers:
            case ForceField:
                model.Members.Remove(Loader);
                return model;
            case Joined:
                return JoinedTextures.Describe(id.GetPath(), model);
            case Carpet:
                return JoinedTextures.DescribeCarpet(id, model);
            case Giant:
                return DescribeGiant(model);
            case PerView:
                return model.Members["perspectives"].Members["gui"].Members.ContainsKey("parent")
                    ? MergeViews(context, model)
                    : ZoomedIcons.Describe(id, model);
            case Noise:
                return Read(context, new Identifier(model.Members["variants"].Items[0].Text));
            case Travellers:
                return ModelLoadingContext.Parse(
                    "{\"parent\":\"minecraft:item/generated\",\"textures\":{\"layer0\":\"" +
                    model.Members["textures"].Members["base"].Text + "\"}}");
            case Patch:
                return ModelLoadingContext.Parse(
                    "{\"parent\":\"minecraft:block/carpet\",\"textures\":{\"wool\":\"" +
                    model.Members["texture"].Text + "\"}}");
            default:
                return model;
        }
    }

    private static JsonValue DescribeGiant(JsonValue model)
    {
        model.Members.Remove(Loader);
        model.Members["parent"] = new JsonValue
        {
            Type = JsonValueType.String,
            Text = model.Members["textures"].Members.ContainsKey("all")
                ? "minecraft:block/cube_all"
                : "minecraft:block/cube"
        };
        return model;
    }

    private static JsonValue MergeViews(ModelLoadingContext context, JsonValue model)
    {
        JsonValue menu = model.Members["perspectives"].Members["gui"];
        JsonValue held = CompositeModel.LoadParent(context, model.Members["base"]);
        JsonValue display = CompositeModel.LoadParent(context, menu).Members["display"];
        foreach (KeyValuePair<string, JsonValue> view in held.Members["display"].Members)
            display.Members.TryAdd(view.Key, view.Value);
        menu.Members["display"] = display;
        return menu;
    }
}
