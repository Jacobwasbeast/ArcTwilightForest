using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcTwilightForest.Mobs.Animals;

public sealed class Bighorn : Sheep
{
    private const float StepVolume = 0.15f;
    private const float GrazingValue = 10.0f;
    private const int Colours = 16;

    private static readonly ResourceLocation[] s_loot = new ResourceLocation[Colours];

    public Bighorn(Level level) : base(level)
    {
        SetSize(TwilightAnimals.Bighorn.Width, TwilightAnimals.Bighorn.Height);
    }

    public override ulong GetType() => TwilightAnimals.Bighorn.GameType;

    public override ResourceLocation GetDefaultLootTable()
    {
        if (IsSheared())
            return TwilightAnimals.Bighorn.Loot;
        DyeColor colour = GetColor();
        int index = colour.BlockData;
        return s_loot[index] ??= new ResourceLocation(TwilightForestMod.Id,
            "entities/bighorn_sheep/" + colour.GetJavaName());
    }

    public override MobGroupData FinalizeMobSpawn(DifficultyInstance difficulty, MobGroupData group, string name)
    {
        group = base.FinalizeMobSpawn(difficulty, group, name);
        SetColor(Random.NextBoolean() ? DyeColor.Brown : DyeColor.FromBlockData(Random.NextInt(Colours)));
        return group;
    }

    public override AgableMob GetBreedOffspring(AgableMob partner)
    {
        var lamb = new Bighorn(Level);
        lamb.SetColor(GetOffspringColor(this, (Animal)partner));
        return lamb;
    }

    public override float GetWalkTargetValue(BlockPos pos)
    {
        Block below = Level.GetBlockState(pos.Below()).GetBlock();
        return below == Blocks.GrassBlock || below == Blocks.Podzol ? GrazingValue : base.GetWalkTargetValue(pos);
    }

    public override SoundEvent GetAmbientSound() => TwilightAnimals.Bighorn.Voice.Ambient;

    public override SoundEvent GetHurtSound(DamageSource source) => TwilightAnimals.Bighorn.Voice.Hurt;

    public override SoundEvent GetDeathSound() => TwilightAnimals.Bighorn.Voice.Death;

    public override void PlayStepSound(BlockPos pos, Block block) =>
        PlaySound(TwilightAnimals.Bighorn.Voice.Step, StepVolume, 1.0f);
}
