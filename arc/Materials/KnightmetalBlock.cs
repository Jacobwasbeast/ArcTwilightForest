using System.Collections.Generic;
using ArcTwilightForest.Building;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Notices;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcTwilightForest.Materials;

public sealed class KnightmetalBlock : BoxedBlock
{
    private const float Spikes = 4.0f;
    private static readonly AABB[] s_box = { PixelBox.Make(1, 1, 1, 15, 15, 15) };

    internal KnightmetalBlock() : base(Material.Metal, MaterialColor.Metal) => DerivedInit();

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        entity.Hurt(TwilightDamage.Knightmetal, Spikes);
    }

    public override void AppendHoverText(ItemInstance itemInstance, Player player, List<HtmlString> lines,
        bool advanced)
    {
        HoverLines.AddGray(lines, "block.twilightforest.knightmetal_block.desc");
    }

    protected override AABB[] GetBoxes(BlockState state) => s_box;
}
