using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Giants;

public class GiantBlock : Block
{
    internal const int Size = 4;
    internal const int Volume = Size * Size * Size;
    [ThreadStatic] private static bool t_isCollapsing;

    internal GiantBlock(Material material) : base(material) => DerivedInit();

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override bool MayPlace(Level level, BlockPos pos)
    {
        for (int i = 0; i < Volume; ++i)
        {
            BlockPos part = GetPart(pos, i);
            if (!level.GetBlock(part).MayReplaceWithPlace(level, part))
                return false;
        }

        return base.MayPlace(level, pos);
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        if (level.IsClientSide)
            return;
        t_isCollapsing = true;
        for (int i = 0; i < Volume; ++i)
            level.SetBlockAndUpdate(GetPart(pos, i), DefaultBlockState);
        t_isCollapsing = false;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (level.IsClientSide || t_isCollapsing)
            return;
        t_isCollapsing = true;
        for (int i = 0; i < Volume; ++i)
        {
            BlockPos part = GetPart(pos, i);
            if (part != pos && level.GetBlock(part) == this)
                level.DestroyBlock(part, false);
        }

        t_isCollapsing = false;
    }

    internal static BlockPos GetPart(BlockPos pos, int index)
    {
        const int Mask = Size - 1;
        return new BlockPos((pos.X & ~Mask) + index / (Size * Size), (pos.Y & ~Mask) + index / Size % Size,
            (pos.Z & ~Mask) + index % Size);
    }
}
