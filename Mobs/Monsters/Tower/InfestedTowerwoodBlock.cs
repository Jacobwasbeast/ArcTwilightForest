using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.GameRules;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Monsters.Tower;

public sealed class InfestedTowerwoodBlock : Block
{
    internal InfestedTowerwoodBlock() : base(Material.Wood, MaterialColor.ColorOrange) => DerivedInit();

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && level.GetGameRules().GetBoolean((int)GameRulesRule.Doblockdrops))
            TowerwoodBorer.Emerge(level, pos);
    }
}
