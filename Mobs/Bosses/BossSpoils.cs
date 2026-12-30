using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Damage;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Loot;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Mobs.Bosses;

internal sealed class BossSpoils
{
    private const int Slots = 27;
    private const int Clouds = 40;
    private const double CloudSpread = 0.075;
    private const float ChestVolume = 128.0f;
    private const float ChestPitch = 0.5f;
    private const float ChestPitchSpread = 0.175f;

    private readonly SimpleContainer _items = new("", Slots);

    internal void Collect(ForestBoss boss, ResourceLocation table, DamageSource source, Player killer)
    {
        LootTableContextBuilder builder = new LootTableContextBuilder(boss.Level).WithLootedEntity(boss)
            .WithDamageSource(source);
        if (killer != null)
            builder.WithPlayer(killer).WithLuck(killer.GetLuck());
        boss.Level.LootTables.Get(table).Fill(_items, boss.GetRandom(), builder.Build());
    }

    internal void MoveTo(ForestBoss boss, BossSpoils heir)
    {
        for (int i = 0; i < Slots; ++i)
        {
            ItemInstance left = heir._items.AddItem(_items.Items[i]);
            if (!left.IsEmpty())
                boss.SpawnAtLocation(left, 0.0f);
            _items.Items[i] = ItemInstance.Empty;
        }
    }

    internal void Deposit(ForestBoss boss, BlockPos pos, Block chest)
    {
        BlockState state = chest.DefaultBlockState.SetValue(ChestBlock.Facing,
            Direction.From2DDataValue(boss.GetRandom().NextInt(4)));
        int top = boss.Level.GetMaxBuildHeight();
        for (BlockPos spot = pos; spot.Y < top; spot = spot.Above())
        {
            if (!TryDeposit(boss.Level, spot, state))
                continue;
            Celebrate(boss, spot);
            return;
        }

        Containers.DropContents(boss.Level, pos, _items);
        Celebrate(boss, pos);
    }

    internal void Save(CompoundTag tag) => ContainerHelper.SaveAllItems(tag, _items.Items);

    internal void Load(CompoundTag tag) => ContainerHelper.LoadAllItems(tag, _items.Items);

    private bool TryDeposit(Level level, BlockPos pos, BlockState chest)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() != chest.GetBlock() && (!CanReplace(level, pos, state) ||
                                                     !level.SetBlockAndUpdate(pos, chest)))
            return false;
        if (level.GetBlockEntity(pos) is not IContainer container)
            return false;
        for (int i = 0; i < Slots && i < container.GetContainerSize(); ++i)
            container.SetItem((uint)i, _items.Items[i]);
        return true;
    }

    private static bool CanReplace(Level level, BlockPos pos, BlockState state) =>
        level.GetBlockEntity(pos) == null && (state.GetMaterial().IsReplaceable() ||
                                              state.GetPistonPushReaction() != PistonPushReaction.Block);

    private static void Celebrate(ForestBoss boss, BlockPos pos)
    {
        Random random = boss.GetRandom();
        boss.Level.PlaySound(null, pos, BossSounds.ChestAppear, boss.GetSoundSource(), ChestVolume,
            (random.NextFloat() - random.NextFloat()) * ChestPitchSpread + ChestPitch, ChestVolume);
        for (int i = 0; i < Clouds; ++i)
            ((ServerLevel)boss.Level).SendParticles(ParticleType.ParticleExplode, false,
                pos.X + 0.5 + Spread(random, i), pos.Y + 0.5 + Spread(random, i), pos.Z + 0.5 + Spread(random, i), 1,
                0.0, 0.0, 0.0, 0.0, null);
    }

    private static double Spread(Random random, int step) => (random.NextDouble() - 0.5) * CloudSpread * step;
}
