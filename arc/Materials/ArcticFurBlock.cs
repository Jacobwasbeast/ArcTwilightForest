using System.Collections.Generic;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Materials;

public sealed class ArcticFurBlock : Block
{
    private const float ShearProgress = 0.2f;
    private const float Softness = 0.1f;

    internal ArcticFurBlock() : base(Material.Wool) => DerivedInit();

    public override float GetDestroyProgress(BlockState state, Player player, Level level, BlockPos pos)
    {
        return player.GetMainHandItem().GetItem() is ShearsItem
            ? ShearProgress
            : base.GetDestroyProgress(state, player, level, pos);
    }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
        entity.CauseFallDamage(fallDistance, Softness);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        HoverLines.AddGray(lines, "block.twilightforest.arctic_fur_block.desc");
    }
}
