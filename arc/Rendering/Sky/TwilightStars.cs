using System;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Rendering.Sky;

internal static class TwilightStars
{
    private const long Seed = 10842L;
    private const int Tries = 3000;
    private const float Distance = 100.0f;
    private const float LeastSize = 0.15f;
    private const float ExtraSize = 0.1f;
    private const float Nearest = 0.01f;

    private static int s_list;

    internal static void Draw()
    {
        if (s_list == 0)
        {
            s_list = GlStateManager.GenLists(1);
            GlStateManager.NewList(s_list, 0);
            Build();
            GlStateManager.EndList(s_list);
        }

        GlStateManager.CallList(s_list);
    }

    private static void Build()
    {
        var random = new Random(Seed);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        for (int i = 0; i < Tries; ++i)
        {
            var place = new Vec3(random.NextFloat() * 2.0f - 1.0f, random.NextFloat() * 2.0f - 1.0f,
                random.NextFloat() * 2.0f - 1.0f);
            double size = LeastSize + random.NextFloat() * ExtraSize;
            double length = place.X * place.X + place.Y * place.Y + place.Z * place.Z;
            if (length > Nearest && length < 1.0)
                AddStar(builder, place, Math.Sqrt(length), size, random.NextDouble() * Math.PI * 2.0);
        }

        builder.End();
    }

    private static void AddStar(BufferBuilder builder, Vec3 place, double length, double size, double roll)
    {
        double x = place.X / length;
        double y = place.Y / length;
        double z = place.Z / length;
        double across = Math.Sqrt(x * x + z * z);
        double sideX = -z / across;
        double sideZ = x / across;
        double upX = -y * sideZ;
        double upY = across;
        double upZ = y * sideX;
        for (int corner = 0; corner < 4; ++corner)
        {
            double angle = roll + corner * Math.PI / 2.0;
            double along = Math.Cos(angle) * size * Math.Sqrt(2.0);
            double above = Math.Sin(angle) * size * Math.Sqrt(2.0);
            builder.Vertex((float)(x * Distance + sideX * along + upX * above), (float)(y * Distance + upY * above),
                (float)(z * Distance + sideZ * along + upZ * above));
        }
    }
}
