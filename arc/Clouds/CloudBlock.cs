using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Clouds;

public class CloudBlock : Block
{
    private const float Softness = 0.1f;
    private const int PuffRate = 2;
    private const int StillPuffRate = 20;

    internal CloudBlock(Material material, MaterialColor color, CloudWeather weather) : base(material, color)
    {
        Weather = weather;
        DerivedInit();
        SetLightBlock(1);
    }

    internal CloudWeather Weather { get; }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
        entity.CauseFallDamage(fallDistance, Softness);
        if (!level.IsClientSide && entity is LivingEntity)
            CloudPuffs.Land(level, entity, fallDistance);
    }

    public override void StepOn(Level level, BlockPos pos, Entity entity)
    {
        bool still = entity.Xd == 0.0 && entity.Zd == 0.0;
        if (level.IsClientSide && entity.TickCount % PuffRate == 0
                               && (!still || level.Random.NextInt(StillPuffRate) == 0) && level.Random.NextBoolean())
            CloudPuffs.Walk(level, pos, entity);
    }

    public override void RandomTick(Level level, BlockPos pos, BlockState state, Random random)
    {
        CloudRain falling = Weather.At(level, pos);
        if (falling != CloudRain.None)
            CloudWeather.Drop(level, pos, falling);
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Destroy;
}
