using System.Collections.Generic;
using ArcTwilightForest.Combat;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Sliders;

public sealed class SlidingTrap : Entity
{
    internal const float Width = 0.98f;
    private const string TimeTag = "Time";
    private const string DirectionTag = "Direction";
    private const string BlockTag = "BlockState";
    private const int WarmUp = 20;
    private const int TurnTime = 60;
    private const int VoidTime = 100;
    private const int LongestSlide = 600;
    private const int CreakInterval = 5;
    private const double Acceleration = 0.04;
    private const float Damage = 5.0f;
    private const float Shove = 2.0f;

    private static readonly Direction[] s_upright =
        { Direction.West, Direction.East, Direction.North, Direction.South };
    private static readonly Direction[] s_alongX =
        { Direction.Down, Direction.UP, Direction.North, Direction.South };
    private static readonly Direction[] s_alongZ = { Direction.Down, Direction.UP, Direction.West, Direction.East };

    private static EntityDataAccessor<int> s_direction;
    private static EntityDataAccessor<int> s_block;

    private int _time;

    public SlidingTrap(Level level) : base(level, true)
    {
        FjDerivedCtorCalls();
        SetSize(Width, Width);
        BlocksBuilding = true;
    }

    internal SlidingTrap(Level level, BlockPos pos, BlockState block) : this(level)
    {
        Block = block;
        MoveTo(pos.X + 0.5, pos.Y, pos.Z + 0.5, 0.0f, 0.0f);
        Heading = ChooseHeading(pos, block);
    }

    internal BlockState Block
    {
        get => ConsolesForever.Blocks.Block.StateById(EntityData.Get(s_block));
        private set => EntityData.Set(s_block, ConsolesForever.Blocks.Block.GetStateId(value), true);
    }

    private Direction Heading
    {
        get => Direction.From3DDataValue(EntityData.Get(s_direction));
        set => EntityData.Set(s_direction, value.Data3D, true);
    }

    internal static void DefineData()
    {
        ulong type = TwilightSliders.TrapType.GetGameType();
        s_direction = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
        s_block = SynchedEntityData.DefineId(type, EntityType.Entity, EntityDataSerializers.Int);
    }

    internal static void Slice(Entity target, double x, double z)
    {
        if (target is not LivingEntity victim)
            return;
        victim.Hurt(TwilightDamage.Slider, Damage);
        victim.Knockback(null, Shove, x - victim.X, z - victim.Z);
    }

    public override ulong GetType() => TwilightSliders.TrapType.GetGameType();

    public override void DefineSynchedData()
    {
        EntityData.Define(s_direction, Direction.Down.Data3D);
        EntityData.Define(s_block, ConsolesForever.Blocks.Block.GetStateId(TwilightSliders.Slider.DefaultBlockState));
    }

    public override bool IsPickable() => !Removed;

    public override bool DisplayFireAnimation() => false;

    public override bool IsPushedByWater() => false;

    public override bool CanRide(Entity vehicle) => false;

    public override void Tick()
    {
        XOld = Xo = X;
        YOld = Yo = Y;
        ZOld = Zo = Z;
        if (++_time > WarmUp)
        {
            Direction heading = Heading;
            Xd += heading.StepX * Acceleration;
            Yd += heading.StepY * Acceleration;
            Zd += heading.StepZ * Acceleration;
            Move(MoverType.Self, Xd, Yd, Zd, false);
        }

        if (!Level.IsClientSide)
            Slide();
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        tag.PutInt(TimeTag, _time);
        tag.PutByte(DirectionTag, (byte)EntityData.Get(s_direction));
        tag.Put(BlockTag, NbtUtils.WriteBlockState(Block));
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        _time = tag.GetInt(TimeTag);
        EntityData.Set(s_direction, tag.GetByte(DirectionTag), true);
        if (NbtUtils.ReadBlockState(tag.GetCompound(BlockTag)) is { } block)
            Block = block;
    }

    private void Slide()
    {
        var pos = new BlockPos(this);
        if (_time == 1)
        {
            if (Level.GetBlockState(pos) != Block)
            {
                Remove();
                return;
            }

            Level.RemoveBlock(pos);
        }

        if (_time % CreakInterval == 0)
            PlaySound(TwilightSounds.SliderMove, 1.0f, 0.9f + Random.NextFloat() * 0.4f);
        if (_time == TurnTime)
        {
            Xd = Yd = Zd = 0.0;
            Heading = Heading.GetOpposite();
        }

        if (HorizontalCollision || VerticalCollision)
            Settle(pos);
        else if (_time > LongestSlide || _time > VoidTime && (pos.Y < 1 || pos.Y > Level.GetMaxBuildHeight()))
            Drop();
        foreach (Entity victim in new List<Entity>(Level.GetEntities(this, BoundingBox, null)))
            Slice(victim, X, Z);
    }

    private void Settle(BlockPos pos)
    {
        BlockState block = Block;
        if (!Level.GetBlockState(pos).GetMaterial().IsReplaceable() ||
            !Level.IsUnobstructed(block.GetBlock().GetShape(block, Level, pos).Move(pos), this))
        {
            Drop();
            return;
        }

        Remove();
        Level.SetBlockAndUpdate(pos, block);
    }

    private void Drop()
    {
        SpawnAtLocation(new ItemInstance(Block.GetBlock()), 0.0f);
        Remove();
    }

    private Direction ChooseHeading(BlockPos pos, BlockState block)
    {
        DirectionAxis axis = block.GetValue(SliderBlock.Axis);
        Direction[] choices = axis == DirectionAxis.X ? s_alongX : axis == DirectionAxis.Z ? s_alongZ : s_upright;
        foreach (Direction side in choices)
        {
            if (Level.IsEmptyBlock(pos.Relative(side)) && !Level.IsEmptyBlock(pos.Relative(side.GetOpposite())))
                return side;
        }

        foreach (Direction side in choices)
        {
            if (Level.IsEmptyBlock(pos.Relative(side)))
                return side;
        }

        return Direction.Down;
    }
}
