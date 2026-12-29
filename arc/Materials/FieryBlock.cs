using ArcTwilightForest.Combat;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Materials;

public sealed class FieryBlock : Block
{
    private const float Heat = 1.0f;

    internal FieryBlock() : base(Material.Metal, MaterialColor.TerracottaBlack) => DerivedInit();

    public override bool IsSolidRender(BlockState state) => false;

    public override float GetShadeBrightness(BlockState state) => 1.0f;

    public override void StepOn(Level level, BlockPos pos, Entity entity)
    {
        if (entity is LivingEntity && !entity.IsFireImmune())
            entity.Hurt(TwilightDamage.Fiery, Heat);
        base.StepOn(level, pos, entity);
    }
}
