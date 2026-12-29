using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Storage;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Shelves;

internal sealed class ShelfSpawner
{
    private const string DelayTag = "Delay";
    private const string EntityTag = "SpawnData";
    private const string TypeTag = "id";
    private const int FirstDelay = 20;
    private const int ShortestDelay = 200;
    private const int DelaySpread = 200;
    private const double PlayerRange = 8.0;
    private const double CrowdRange = 12.0;
    private const int Crowd = 4;
    private const double Spread = 2.0;
    private const int BurnSeconds = 10;
    private const int BurningTries = 5;
    private const float FullTurn = 360.0f;

    private CompoundTag _entity;
    private int _delay = FirstDelay;

    internal void SetEntity(ulong type)
    {
        _entity = new CompoundTag();
        _entity.PutString(TypeTag, EntityIO.GetKey(type).ToString());
    }

    internal void Load(CompoundTag tag)
    {
        _delay = tag.Contains(DelayTag) ? tag.GetShort(DelayTag) : FirstDelay;
        _entity = tag.Contains(EntityTag) ? tag.GetCompound(EntityTag) : null;
    }

    internal void Save(CompoundTag tag)
    {
        tag.PutShort(DelayTag, (short)_delay);
        if (_entity != null)
            tag.Put(EntityTag, _entity.Copy());
    }

    internal void Tick(ChiseledShelfBlockEntity shelf)
    {
        Level level = shelf.Level;
        BlockPos pos = shelf.Pos;
        if (level.GetNearestPlayer(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, PlayerRange, false, -1.0) == null)
            return;
        if (_delay > 0)
        {
            --_delay;
            return;
        }

        int slot = PickSlot(shelf, level.Random);
        if (slot < 0)
            ChiseledShelfBlock.StopHaunting(level, pos);
        else if (!IsCrowded(level, pos))
            Release(shelf, slot, false);
        _delay = ShortestDelay + level.Random.NextInt(DelaySpread);
    }

    internal void ReleaseBurning(ChiseledShelfBlockEntity shelf)
    {
        for (int slot = 0; slot < ChiseledShelfBlock.SlotCount; ++slot)
        {
            if (shelf.GetItem((uint)slot).IsEmpty())
                continue;
            for (int i = 0; i <= BurningTries && !Release(shelf, slot, true); ++i)
            {
            }
        }
    }

    private static int PickSlot(ChiseledShelfBlockEntity shelf, Random random)
    {
        int picked = -1;
        int seen = 0;
        for (int slot = 0; slot < ChiseledShelfBlock.SlotCount; ++slot)
        {
            if (!shelf.GetItem((uint)slot).IsEmpty() && random.NextInt(++seen) == 0)
                picked = slot;
        }

        return picked;
    }

    private bool IsCrowded(Level level, BlockPos pos)
    {
        AABB box = AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1, pos.Y + 1, pos.Z + 1).Grow(CrowdRange);
        int near = 0;
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(Mob), box))
        {
            if (entity.GetEncodeId().ToString() == _entity?.GetString(TypeTag))
                ++near;
        }

        return near >= Crowd;
    }

    private bool Release(ChiseledShelfBlockEntity shelf, int slot, bool burns)
    {
        Level level = shelf.Level;
        BlockPos front = shelf.Pos.Relative(ChiseledShelfBlock.GetFront(level.GetBlockState(shelf.Pos)));
        if (_entity == null || level.GetDifficulty() == Difficulty.Peaceful ||
            !level.GetBlockState(front).GetMaterial().IsReplaceable())
            return false;
        Random random = level.Random;
        double x = front.X + (random.NextDouble() - random.NextDouble()) * Spread;
        double y = shelf.Pos.Y + (random.NextDouble() - random.NextDouble());
        double z = front.Z + (random.NextDouble() - random.NextDouble()) * Spread;
        if (OldChunkStorage.LoadEntity(_entity, level, x, y, z, false) is not Mob mob)
            return false;
        mob.MoveTo(x, y, z, random.NextFloat() * FullTurn, 0.0f);
        if (level.GetCollisionAABBs(mob, mob.BoundingBox, false, false, false).Count > 0)
        {
            Level.ReleaseDropped(mob);
            return false;
        }

        if (burns)
            mob.SetSecondsOnFire(BurnSeconds);
        if (_entity.Size() == 1)
            mob.FinalizeMobSpawn(level.GetCurrentDifficultyAt(new BlockPos(mob)), null, "");
        OldChunkStorage.AddEntityToWorld(mob, level);
        mob.SpawnAnim();
        shelf.Empty(slot);
        return true;
    }
}
