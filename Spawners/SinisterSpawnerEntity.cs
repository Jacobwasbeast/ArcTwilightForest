using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcTwilightForest.Candles;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Loot;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using GameBlock = ConsolesForever.Blocks.Block;

namespace ArcTwilightForest.Spawners;

public sealed class SinisterSpawnerEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string LootTag = "LootTable";
    private const string OminousLoot = "twilightforest:blocks/ominous_spawner_drops";

    private string _loot = "";

    public SinisterSpawnerEntity() => Spawner = new SinisterSpawner(this);

    internal SinisterSpawner Spawner { get; private set; }

    public override ulong GetType() => TwilightSpawners.SinisterType.GetGameType();

    public override void Tick() => Spawner.Tick();

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Spawner.Load(tag);
        _loot = tag.GetString(LootTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Spawner.Save(tag);
        if (_loot.Length > 0)
            tag.PutString(LootTag, _loot);
        return tag;
    }

    public void FromClientTag(CompoundTag tag) => Spawner.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag) => Spawner.SaveForClient(tag);

    public override bool TriggerEvent(int id, int param) =>
        Spawner.OnEventTriggered(id) != 0 || base.TriggerEvent(id, param);

    public override bool OnlyOpCanSetNbt() => true;

    public override BlockEntity Clone()
    {
        var copy = new SinisterSpawnerEntity();
        Clone(copy);
        return copy;
    }

    internal void Prepare(ulong mob, int spawnRange, int crowdRange)
    {
        _loot = OminousLoot;
        Spawner.SetSparks(new[] { CandleFlames.Ominous });
        Spawner.Aim(mob, spawnRange, crowdRange);
        SetChanged();
    }

    internal void DropLoot(Player player)
    {
        if (_loot.Length == 0)
            return;
        LootTableContext context = new LootTableContextBuilder((ServerLevel)Level).WithPlayer(player)
            .WithLuck(player.GetLuck()).Build();
        foreach (ItemInstance item in Level.LootTables.Get(new ResourceLocation(_loot))
                     .GetRandomItems(Level.Random, context))
            GameBlock.PopResource(Level, Pos, item);
    }
}
