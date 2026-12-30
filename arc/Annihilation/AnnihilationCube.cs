using ArcTwilightForest.Combat;
using ArcTwilightForest.Geometry;
using ArcTwilightForest.Projectiles;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Annihilation;

public sealed class AnnihilationCube : ForestProjectile
{
    internal const float Width = 1.0f;
    private const string StackTag = "CubeOfAnnihilationStack";
    private const float LaunchSpeed = 1.5f;
    private const double Speed = 0.5;
    private const float Reach = 16.0f;
    private const float CatchDistance = 2.0f;
    private const float Damage = 10.0f;
    private const int HurryTicks = 60;
    private const double Margin = 0.2;

    private ItemInstance _stack = ItemInstance.Empty;
    private bool _isBlocked;

    public AnnihilationCube(Level level) : base(level) => SetSize(Width, Width);

    internal AnnihilationCube(Level level, LivingEntity owner, ItemInstance stack) : base(level, owner)
    {
        SetSize(Width, Width);
        _stack = stack;
        ShootFromRotation(owner, owner.XRot, owner.YRot, 0.0f, LaunchSpeed, 1.0f);
    }

    public override ulong GetType() => TwilightAnnihilation.CubeType.GetGameType();

    public override float GetGravity() => 0.0f;

    public override bool CanChangeDimensions() => false;

    public override void Tick()
    {
        base.Tick();
        if (Level.IsClientSide || Removed)
            return;
        LivingEntity owner = GetOwner();
        if (owner == null || owner.Removed || !owner.IsAlive() || owner.Level != Level)
        {
            Remove();
            return;
        }

        bool isReturning = _isBlocked || !owner.IsUsingItem();
        if (isReturning && DistanceTo(owner) < CatchDistance)
        {
            Remove();
            return;
        }

        FlyTowards(owner, isReturning ? 0.0f : Reach);
        SweepBlocks();
    }

    public override void Remove()
    {
        base.Remove();
        if (Owner != null && Owner.IsUsingItem() && Owner.UseItem.GetItem() is AnnihilationCubeItem)
            Owner.StopUsingItem();
    }

    public override void AddAdditonalSaveData(CompoundTag tag)
    {
        base.AddAdditonalSaveData(tag);
        tag.Put(StackTag, _stack.Save(new CompoundTag()));
    }

    public override void ReadAdditionalSaveData(CompoundTag tag)
    {
        base.ReadAdditionalSaveData(tag);
        _stack = new ItemInstance(tag.GetCompound(StackTag));
    }

    protected override void HitEntity(Entity target)
    {
        LivingEntity owner = GetOwner();
        if (!Level.IsClientSide && target is LivingEntity && target != owner &&
            target.Hurt(ForestStrike.Spike(this, owner), Damage))
            TickCount += HurryTicks;
    }

    protected override void HitBlock(HitResult wall)
    {
        if (!Level.IsClientSide)
            SweepBlocks();
    }

    private void FlyTowards(LivingEntity owner, float reach)
    {
        Vec3 look = owner.GetLookAngle();
        var course = new Vector3d(owner.X + look.X * reach - X,
            owner.Y + owner.GetEyeHeight() + look.Y * reach - Y - Width / 2.0, owner.Z + look.Z * reach - Z);
        double distance = course.Length;
        if (distance > Speed)
            course *= Speed / distance;
        (Xd, Yd, Zd) = (course.X, course.Y, course.Z);
    }

    private void SweepBlocks()
    {
        if (GetOwner() is not Player player)
            return;
        AABB box = BoundingBox;
        var low = new BlockPos(box.MinX - Margin, box.MinY - Margin, box.MinZ - Margin);
        var high = new BlockPos(box.MaxX + Margin, box.MaxY + Margin, box.MaxZ + Margin);
        foreach (BlockPos pos in BlockBox.Each(low, high))
        {
            if (!Level.IsEmptyBlock(pos) && !Annihilator.TryRemove(player, pos))
                _isBlocked = true;
        }
    }
}
