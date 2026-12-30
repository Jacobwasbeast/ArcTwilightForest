using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;
namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class RoomPlanner
{
    private const int DeepestRoom = 30;
    private const int TallRoom = 11;
    private const int LowJoint = 7;
    private const float ClearSkyShare = 1.5f;

    private readonly LandmarkLayout _layout;
    private readonly Random _random;
    private readonly WingPlanner _wings;
    private readonly List<BoundingBox> _footings = new();

    internal RoomPlanner(LandmarkLayout layout, WingPlanner wings)
    {
        _layout = layout;
        _random = layout.Random;
        _wings = wings;
    }

    internal IReadOnlyList<BoundingBox> Footings => _footings;

    internal static TemplateJoint TurnRoof(TemplateJoint joint, JoinedTemplate room) =>
        TurnUpright(joint, room, Direction.UP);

    internal bool TryAdd(string template, TemplateJoint door, int size, bool isOnGround, int depth)
    {
        if (JoinedTemplate.Find(template, door, TowerJoints.Room, _random) is not { } join)
            return false;
        var room = new WingRoom(join, new RoomPlan(size, isOnGround, HasClearSky(join.Spot.Box)), _random);
        if (_layout.FindCollision(room.Box) != null)
            return false;
        _layout.Add(room);
        Finish(room, depth, null);
        return true;
    }

    internal bool TryRoof(string template, TemplateJoint joint, bool canOverlap)
    {
        if (JoinedTemplate.Find(template, joint, TowerJoints.Roof, _random) is not { } join)
            return false;
        BoundingBox box = join.Spot.Box;
        BoundingBox core = IsFlat(box)
            ? new BoundingBox(box.X0, box.GetYSpan() > 1 ? box.Y0 + 1 : box.Y0, box.Z0, box.X1, box.Y1, box.Z1)
            : new BoundingBox(box.X0 + 1, box.Y0 + 1, box.Z0 + 1, box.X1 - 1, box.Y1, box.Z1 - 1);
        if (!canOverlap && _layout.FindCollision(core) != null)
            return false;
        _layout.Add(new TowerPart(join, PartRole.Plain, TowerMasonry.Soft));
        return true;
    }

    internal void AddDecor(string pool, TemplateJoint joint)
    {
        if (JoinedTemplate.Find(TowerPools.Get(pool).Pick(_random), joint, TowerJoints.Decor, _random) is { } join)
            _layout.Add(new RoomDecor(join));
    }

    private static TemplateJoint TurnUpright(TemplateJoint joint, JoinedTemplate room, Direction front) =>
        joint with { Front = front, Top = room.Source.Heading.GetOpposite() };

    private static bool IsFlat(BoundingBox box) => box.GetXSpan() < 2 || box.GetYSpan() < 2 || box.GetZSpan() < 2;

    private void Finish(WingRoom room, int depth, string below)
    {
        IReadOnlyList<TemplateJoint> joints = room.Join.Spare;
        for (int i = 0; i < joints.Count; ++i)
        {
            TemplateJoint joint = joints[i];
            if (joint.Target == TowerJoints.Bridge)
                AddWing(room, joint, depth);
            else if (joint.Target == TowerJoints.Roof && !room.HasLadderUp)
                AddRoof(room, joint);
            else if (joint.Target == TowerJoints.Beard && !room.HasLadderDown)
                AddBeard(room, joint);
            else if (joint.Target == TowerJoints.Decor)
                AddDecor("room_decor", joint);
            if (i == room.Ladder)
                AddRoomAbove(room, joint, depth, below);
        }
    }

    private void AddWing(WingRoom room, TemplateJoint joint, int depth)
    {
        if (room.Size < 1)
            return;
        int storey = room.HasLadderUp ? room.HasLadderDown ? 1 : 0 : 2;
        bool isEnd = depth > DeepestRoom || _random.NextInt(storey * 2 + 1) == 0;
        if (isEnd || room.IsOnGround || room.Box.GetYSpan() > TallRoom && room.GetRise(joint) < LowJoint)
            _wings.Cover(joint, true);
        else
            _wings.Extend(joint, new WingPlan(false, false, depth, null, room.Size - _random.NextInt(2)));
    }

    private void AddRoof(WingRoom room, TemplateJoint joint)
    {
        TemplateJoint turned = TurnRoof(joint, room.Join);
        foreach (string roof in TowerPools.GetRooms(room.Size, "roof").Shuffle(_random))
        {
            if (TryRoof(roof, turned, false))
                return;
        }

        TryRoof(TowerPools.GetRooms(room.Size, "roof_fallback").Pick(_random), turned, true);
    }

    private void AddBeard(WingRoom room, TemplateJoint joint)
    {
        TemplateJoint turned = TurnUpright(joint, room.Join, Direction.Down);
        if (room.IsOnGround)
        {
            TryBeard(TowerPools.GetRooms(room.Size, "trim").Pick(_random), turned, true, true);
            return;
        }

        foreach (string beard in TowerPools.GetRooms(room.Size, "beard").Shuffle(_random))
        {
            if (TryBeard(beard, turned, false, false))
                return;
        }

        TryBeard(TowerPools.GetRooms(room.Size, "beard_fallback").Pick(_random), turned, true, false);
    }

    private bool TryBeard(string template, TemplateJoint joint, bool canOverlap, bool isFooting)
    {
        if (JoinedTemplate.Find(template, joint, TowerJoints.Beard, _random) is not { } join)
            return false;
        BoundingBox box = join.Spot.Box;
        BoundingBox core = IsFlat(box)
            ? new BoundingBox(box.X0, box.Y0, box.Z0, box.X1, box.GetYSpan() > 1 ? box.Y1 - 1 : box.Y1, box.Z1)
            : new BoundingBox(box.X0 + 1, box.Y0, box.Z0 + 1, box.X1 - 1, box.Y1 - 1, box.Z1 - 1);
        if (!canOverlap && _layout.FindCollision(core) != null)
            return false;
        const int Order = -1;
        const int FootingDelta = 4;
        _layout.Add(new TowerPart(join, new PartRole(Order, isFooting ? BeardKind.Box : BeardKind.None, FootingDelta,
            IsBuried: isFooting), TowerMasonry.Soft));
        if (isFooting)
            _footings.Add(box);
        return true;
    }

    private void AddRoomAbove(WingRoom room, TemplateJoint ladder, int depth, string below)
    {
        TemplatePool pool = TowerPools.GetRooms(room.Size, "ladder_" + ladder.Target[^1]);
        string template = pool.Pick(_random);
        if (template == room.Join.Name || template == below)
            template = pool.Pick(_random);
        var top = new BlockPos(ladder.Pos.X, room.Box.Y1, ladder.Pos.Z);
        if (JoinedTemplate.Find(template, top, ladder.Front, ladder.Top, ladder.Target, _random) is { } join)
        {
            bool canClimb = HasClearSky(join.Spot.Box) && room.Join.Source.Front.Axis != DirectionAxis.Y &&
                            _random.NextBoolean();
            var above = new WingRoom(join, new RoomPlan(room.Size, false, canClimb), _random);
            BoundingBox box = above.Box;
            if (_layout.FindCollision(new BoundingBox(box.X0 + 1, box.Y0, box.Z0 + 1, box.X1 - 1, box.Y1, box.Z1 - 1))
                == null)
            {
                _layout.Add(above);
                Finish(above, depth + 1, room.Join.Name);
                return;
            }
        }

        foreach (TemplateJoint joint in room.Join.Spare)
        {
            if (joint.Target != TowerJoints.Roof)
                continue;
            AddRoof(room, joint);
            return;
        }
    }

    private bool HasClearSky(BoundingBox box)
    {
        int rise = Mth.Ceil(box.GetYSpan() * ClearSkyShare);
        return _layout.FindCollision(new BoundingBox(box.X0, box.Y1 + 1, box.Z0, box.X1, box.Y1 + rise, box.Z1)) ==
               null;
    }
}
