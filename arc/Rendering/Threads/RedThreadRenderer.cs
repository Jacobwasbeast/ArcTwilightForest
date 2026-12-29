using Arc.Api.Client.Models;
using ArcTwilightForest.Building;
using ArcTwilightForest.Threads;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Threads;

internal sealed class RedThreadRenderer : BlockEntityRenderer
{
    private const float Pixels = 16.0f;
    private const float FullLight = 240.0f;

    private static readonly ResourceLocation s_art = new("twilightforest:textures/entity/red_thread.png");

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (!ThreadSight.IsSharp(Minecraft.GetInstance().Player))
            return;
        Level level = blockEntity.Level;
        BlockState state = level.GetBlockState(blockEntity.Pos);
        if (state.GetBlock() is not RedThreadBlock)
            return;
        BindTexture(s_art);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        GlStateManager.DisableLighting();
        GlStateManager.DisableCull();
        GlStateManager.DisableDepthTest();
        GlStateManager.MultiTexCoord2f(FullLight, FullLight);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        builder.Begin();
        foreach (Direction face in Direction.Values)
        {
            if (!SideFlags.Has(state, face))
                continue;
            Draw(builder, face, ThreadPiece.Centre);
            foreach (Direction arm in Direction.Values)
                if (arm.Axis != face.Axis && RedThreadBlock.Connects(level, blockEntity.Pos, state, face, arm))
                    Draw(builder, face, ThreadPiece.Find(face, arm));
        }

        builder.End();
        GlStateManager.EnableDepthTest();
        GlStateManager.EnableCull();
        GlStateManager.EnableLighting();
        GlStateManager.PopMatrix();
    }

    private static void Draw(BufferBuilder builder, Direction face, ThreadPiece piece)
    {
        for (int i = 0; i < ThreadPiece.Corners; ++i)
        {
            ModelVertex corner = piece.GetCorner(face, i);
            builder.VertexUV(corner.X / Pixels, corner.Y / Pixels, corner.Z / Pixels, corner.U / Pixels,
                corner.V / Pixels);
        }
    }
}
