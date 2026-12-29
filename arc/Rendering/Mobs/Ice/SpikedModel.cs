using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;

namespace ArcTwilightForest.Rendering.Mobs.Ice;

internal abstract class SpikedModel : ShapeModel
{
    protected const int SpikeCount = 16;

    protected SpikedModel(string shape) : base(shape, null)
    {
        for (int i = 0; i < SpikeCount; ++i)
        {
            Spikes[i] = Part("spike_" + i);
            Tips[i] = Child(Spikes[i], "cube_" + i);
        }
    }

    protected ModelPart[] Spikes { get; } = new ModelPart[SpikeCount];
    protected ModelPart[] Tips { get; } = new ModelPart[SpikeCount];
}
