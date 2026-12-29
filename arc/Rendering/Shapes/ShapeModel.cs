using System.Collections.Generic;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Shapes;

internal abstract class ShapeModel : Model
{
    protected const float Stride = 0.6662f;
    protected const float Swing = 1.4f;
    private const float YoungBody = 0.5f;
    private const float YoungHead = 0.75f;
    private const float BodyDrop = 24.0f;

    private readonly Dictionary<string, ModelPart> _parts;
    private readonly ModelPart[] _roots;
    private readonly ModelPart _head;
    private readonly YoungPose? _youngPose;

    protected ShapeModel(string shape, YoungPose? youngPose)
    {
        _parts = ShapeReader.Read(shape, this);
        _roots = new ModelPart[_parts.Count];
        _parts.Values.CopyTo(_roots, 0);
        _parts.TryGetValue("head", out _head);
        _youngPose = youngPose;
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        if (!Young)
        {
            foreach (ModelPart part in _roots)
                part.Render(scale, useDisplayList, false);
            return;
        }

        if (_youngPose is { } pose)
            RenderLargeHead(pose, scale, useDisplayList);
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(YoungBody, YoungBody, YoungBody);
        GlStateManager.Translatef(0.0f, BodyDrop * scale, 0.0f);
        foreach (ModelPart part in _roots)
        {
            if (_youngPose == null || part != _head)
                part.Render(scale, useDisplayList, false);
        }

        GlStateManager.PopMatrix();
    }

    private void RenderLargeHead(YoungPose pose, float scale, bool useDisplayList)
    {
        GlStateManager.PushMatrix();
        if (pose.IsHeadShrunk)
            GlStateManager.Scalef(YoungHead, YoungHead, YoungHead);
        GlStateManager.Translatef(0.0f, pose.HeadY * scale, pose.HeadZ * scale);
        _head.Render(scale, useDisplayList, false);
        GlStateManager.PopMatrix();
    }

    protected ModelPart Part(string name) => _parts[name];

    protected static ModelPart Child(ModelPart parent, string name) =>
        parent.Children.Find(child => child.Name == name) ?? throw new KeyNotFoundException(name);
}
