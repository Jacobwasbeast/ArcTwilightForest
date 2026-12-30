using System.Collections.Generic;
using Arc;
using ArcTwilightForest.Miniatures;
using ArcTwilightForest.Rendering;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Hooks;

[Mixin(typeof(HitOutlineRenderer))]
public static class BlockOutlineHooks
{
    [WrapCall("RenderHitOutline", "Block::GetOutlineAABBs")]
    public static bool Outlining(Block block, ref BlockState state, ref Level level, ref BlockPos pos,
        ref List<AABB> boxes)
    {
        if (block is MiniatureBlock)
            return false;
        if (!GiantOutline.IsHandy(Minecraft.GetInstance().Player))
            return true;
        boxes.Add(GiantOutline.At(pos));
        return false;
    }
}
