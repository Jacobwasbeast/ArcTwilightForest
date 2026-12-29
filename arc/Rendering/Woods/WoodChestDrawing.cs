using System;
using ArcTwilightForest.Woods.Chests;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Woods;

internal static class WoodChestDrawing
{
    private const float CrackScale = 4.0f;

    private static readonly WoodChestHalf s_single = new(1.0f, 14, 7.0f, 2);
    private static readonly WoodChestHalf s_left = new(0.0f, 15, 0.0f, 1);
    private static readonly WoodChestHalf s_right = new(1.0f, 15, 15.0f, 1);

    internal static void Register()
    {
        foreach (WoodChestBlock chest in WoodChests.All)
        {
            ResourceLocation art = WoodChestArt.Of(chest.Wood, chest.IsTrapped).Single;
            DrawnItems.Register(chest, (renderer, stack, holder, transform, alpha, leftHand) => DrawItem(art));
        }
    }

    internal static void Draw(ChestBlockEntity chest, WoodChestBlock block, BlockState state, double x, double y,
        double z, float a, int breakProgress, bool translucent, float alpha, bool useDisplayList)
    {
        chest.CheckNeighbors();
        WoodChestArt art = WoodChestArt.Of(block.Wood, block.IsTrapped);
        ChestBlockSide side = state.GetValue(ChestBlock.Side);
        bool isLeft = side == ChestBlock.Left;
        bool isSingle = side == ChestBlock.Single;
        ResourceLocation half = isLeft ? art.Left : art.Right;
        Bind(breakProgress >= 0 ? BlockEntityRenderer.BreakingLocations[breakProgress] : isSingle ? art.Single : half);
        if (breakProgress >= 0)
            StartCracks();
        GlStateManager.EnableDepthTest();
        GlStateManager.DepthFunc(3);
        GlStateManager.DepthMask(true);
        if (translucent)
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, alpha);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        Turn(state.GetValue(ChestBlock.Facing));
        WoodChestHalf model = isLeft ? s_left : s_right;
        (isSingle ? s_single : model).Draw(GetOpenness(chest, a), useDisplayList);
        GlStateManager.PopMatrix();
        if (translucent)
            GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        if (breakProgress >= 0)
            StopCracks();
    }

    internal static void DrawSingle(ResourceLocation art)
    {
        Bind(art);
        s_single.Draw(0.0f, true);
    }

    private static void DrawItem(ResourceLocation art)
    {
        GlStateManager.PushMatrix();
        Turn(Direction.South);
        DrawSingle(art);
        Bind(Textures.BlocksLocation);
        GlStateManager.PopMatrix();
    }

    private static float GetOpenness(ChestBlockEntity chest, float a)
    {
        ChestBlockEntity partner = chest.PartnerDirection == null
            ? null
            : ChestBlockEntity.LockNeighbour(chest.NorthNeighbour ?? chest.SouthNeighbour ??
                chest.EastNeighbour ?? chest.WestNeighbour);
        float own = Blend(chest, a);
        return partner == null ? own : MathF.Max(own, Blend(partner, a));
    }

    private static float Blend(ChestBlockEntity chest, float a) => chest.OpenOld + (chest.Open - chest.OpenOld) * a;

    private static void Turn(Direction facing)
    {
        GlStateManager.Translatef(0.5f, 0.0f, 0.5f);
        GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-0.5f, 0.0f, -0.5f);
    }

    private static void StartCracks()
    {
        GlStateManager.MatrixMode(2);
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(CrackScale, CrackScale, 1.0f);
        GlStateManager.MatrixMode(0);
    }

    private static void StopCracks()
    {
        GlStateManager.MatrixMode(2);
        GlStateManager.PopMatrix();
        GlStateManager.MatrixMode(0);
    }

    private static void Bind(ResourceLocation art) => Minecraft.GetInstance().Textures.BindTexture(art);
}
