using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class WingPlanner
{
    private const int CoverNear = 1;
    private const int CoverFar = 3;

    private readonly LandmarkLayout _layout;
    private readonly Random _random;

    internal WingPlanner(LandmarkLayout layout)
    {
        _layout = layout;
        _random = layout.Random;
        Rooms = new RoomPlanner(layout, this);
    }

    internal RoomPlanner Rooms { get; }

    internal void Extend(TemplateJoint joint, WingPlan plan)
    {
        if (!plan.IsOnGround)
        {
            if (plan.IsCentral
                    ? TryBridges("bridge_from_central", joint, plan, true)
                    : TryBridges("room_bridge", joint, plan, false) ||
                      TryBridges("end_bridge", joint, plan with { Largest = 0, IsTiny = true }, false))
                return;
        }

        if (plan.IsCentral)
            TryBridge(TowerPools.Get("bridge_from_central_fallback").Pick(_random), joint, plan, true);
        else if (!TryBridge(TowerPools.Get("room_bridge_fallback").Pick(_random), joint, plan with { IsTiny = true },
                     true))
            Cover(joint, plan.IsOnGround);
    }

    internal void Cover(TemplateJoint joint, bool isBlind)
    {
        BlockPos near = joint.Pos.Relative(joint.Front, CoverNear);
        BlockPos far = joint.Pos.Relative(joint.Front, CoverFar);
        bool isSolid = isBlind || _layout.FindCollision(BoundingBox.CreateProper(near.X, near.Y, near.Z,
            far.X, far.Y, far.Z)) != null;
        string template = TowerPools.Get(isSolid ? "door_stopper_fallback" : "door_stopper").Pick(_random);
        if (JoinedTemplate.Find(template, joint, TowerJoints.Bridge, _random) is { } join)
            _layout.Add(new WingBridge(join, false));
    }

    private bool TryBridges(string pool, TemplateJoint joint, WingPlan plan, bool canOverlap)
    {
        foreach (string bridge in TowerPools.Get(pool).Shuffle(_random))
        {
            if (TryBridge(bridge, joint, plan, canOverlap))
                return true;
        }

        return false;
    }

    private bool TryBridge(string template, TemplateJoint joint, WingPlan plan, bool canOverlap)
    {
        string name = plan.IsCentral ? TowerJoints.CentralBridge : TowerJoints.Bridge;
        if (JoinedTemplate.Find(template, joint, name, _random) is not { } join ||
            !canOverlap && _layout.FindCollision(join.Spot.Box) != null || !TryRoom(join, plan))
            return false;
        _layout.Add(new WingBridge(join, plan.IsCentral));
        return true;
    }

    private bool TryRoom(JoinedTemplate bridge, WingPlan plan)
    {
        int depth = plan.Depth + 2;
        if (plan.Room != null)
            return bridge.Spare.Count > 0 && Rooms.TryAdd(plan.Room, bridge.Spare[0], TowerPools.LargestRoom,
                plan.IsOnGround, depth);
        int smallest = plan.IsTiny ? TowerPools.SmallestRoom : TowerPools.SmallestRoom + 1;
        foreach (TemplateJoint joint in bridge.Spare)
        {
            for (int size = System.Math.Max(0, plan.Largest - 1); size >= smallest; --size)
            {
                if (Rooms.TryAdd(TowerPools.GetRooms(size).Pick(_random), joint, size, plan.IsOnGround, depth))
                    return true;
            }
        }

        return false;
    }
}
