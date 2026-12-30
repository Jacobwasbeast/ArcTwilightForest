using System;
using System.Collections.Generic;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal sealed class TowerPlanner
{
    private const string FoyerTemplate = "lich_tower/tower_foyer";
    private const string DecorTemplate = "lich_tower/foyer_decor";
    private const string BaseTemplate = "lich_tower/tower_base";
    private const string TrimTemplate = "lich_tower/central_trim";
    private const string SliceTemplate = "lich_tower/tower_slice";
    private const string BossRoomTemplate = "lich_tower/tower_boss_room";
    private const string BossFloorTemplate = "lich_tower/tower_boss_boundary";
    private const string BossRoofTemplate = "lich_tower/tower_boss_roof";
    private const int YardDepth = 24;
    private const int Sides = 4;
    private const float ShelfChance = 0.5f;
    private const int FewestSegments = 12;
    private const int SegmentSpread = 4;
    private const int LowBridge = 6;
    private const int FirstMobBridge = 6;
    private const int MobBridgeGap = 2;
    private const int MobBridgeSpread = 4;
    private const int GalleryJoint = 2;
    private const int GalleryOdds = 10;
    private const int TrimOrder = -2;

    private readonly LandmarkLayout _layout;
    private readonly Random _random;
    private readonly WingPlanner _wings;

    internal TowerPlanner(LandmarkLayout layout)
    {
        _layout = layout;
        _random = layout.Random;
        _wings = new WingPlanner(layout);
    }

    internal void Lay()
    {
        Direction facing = Direction.From2DDataValue(_random.NextInt(Sides));
        if (JoinedTemplate.Find(FoyerTemplate, _layout.Start.Relative(facing, YardDepth), Direction.UP, facing,
                TowerJoints.Vestibule, _random) is not { } join)
            return;
        var foyer = new TowerFoyer(join, _random.NextBoolean());
        _layout.Add(foyer);
        TowerBase tower = null;
        var shelves = new List<BlockPos>();
        foreach (TemplateJoint joint in join.Spare)
        {
            if (joint.Target == TowerJoints.Base)
                tower = LayBase(joint);
            else if (joint.Target == TowerJoints.Shelf && _random.NextFloat() <= ShelfChance)
                AddShelf(joint, shelves);
        }

        if (tower != null)
            new YardPlanner(_layout, foyer).Lay(new FencePlanner(_layout, tower, _wings.Rooms.Footings));
    }

    private void AddShelf(TemplateJoint joint, List<BlockPos> shelves)
    {
        foreach (BlockPos shelf in shelves)
        {
            if (shelf.Y == joint.Pos.Y && Math.Abs(shelf.X - joint.Pos.X) + Math.Abs(shelf.Z - joint.Pos.Z) < 2)
                return;
        }

        if (JoinedTemplate.Find(DecorTemplate, joint, TowerJoints.Shelf, _random) is not { } join)
            return;
        _layout.Add(new FoyerShelf(join));
        shelves.Add(joint.Pos);
    }

    private TowerBase LayBase(TemplateJoint door)
    {
        if (JoinedTemplate.Find(BaseTemplate, door, TowerJoints.Base, _random) is not { } join)
            return null;
        var tower = new TowerBase(join);
        _layout.Add(tower);
        bool hasCasket = false;
        foreach (TemplateJoint joint in join.Spare)
        {
            switch (joint.Target)
            {
                case TowerJoints.Below:
                    LaySegments(joint);
                    break;
                case TowerJoints.Bridge when !hasCasket:
                    hasCasket = true;
                    _wings.Extend(joint, new WingPlan(true, true, 1,
                        TowerPools.GetRooms(TowerPools.LargestRoom, "special").Pick(_random)));
                    break;
                case TowerJoints.Bridge when tower.GetRise(joint) < LowBridge:
                    _wings.Extend(joint, new WingPlan(true, true, 1));
                    break;
                case TowerJoints.Decor:
                    _wings.Rooms.AddDecor("center_decor", joint);
                    break;
                case TowerJoints.Trim:
                    AddPart(TrimTemplate, joint, TowerJoints.Trim,
                        new PartRole(TrimOrder, BeardKind.Box, 1, IsBuried: true));
                    break;
            }
        }

        return tower;
    }

    private void LaySegments(TemplateJoint floor)
    {
        int count = FewestSegments + _random.NextInt(SegmentSpread);
        var segments = new List<TowerSegment>();
        int untilMobBridge = _random.NextInt(FirstMobBridge);
        for (int i = 0; i < count; ++i)
        {
            if (JoinedTemplate.Find(SliceTemplate, floor, TowerJoints.Below, _random) is not { } join)
                break;
            var segment = new TowerSegment(join, i + 2, untilMobBridge == 0, i > count >> 1, i == count - 1);
            _layout.Add(segment);
            segments.Add(segment);
            if (!join.TryFind(TowerJoints.Above, out floor))
                break;
            untilMobBridge = untilMobBridge == 0
                ? MobBridgeGap + _random.NextInt(MobBridgeSpread)
                : untilMobBridge - 1;
        }

        LayBossRoom(floor, segments.Count + 2);
        if (segments.Count == 0)
            return;
        Extend(segments[^1]);
        for (int i = 0; i < segments.Count - 1; ++i)
            Extend(segments[i]);
    }

    private void LayBossRoom(TemplateJoint floor, int depth)
    {
        if (JoinedTemplate.Find(BossRoomTemplate, floor, TowerJoints.Below, _random) is not { } join)
            return;
        _layout.Add(new LichChamber(join));
        if (join.TryFind(TowerJoints.Above, out TemplateJoint ceiling))
            AddPart(BossRoofTemplate, ceiling, TowerJoints.Below, PartRole.Plain);
        if (JoinedTemplate.Find(BossFloorTemplate, floor, TowerJoints.Below, _random) is { } boundary)
            _layout.Add(new TowerSegment(boundary, depth, false, false, false));
    }

    private void Extend(TowerSegment segment)
    {
        IReadOnlyList<TemplateJoint> joints = segment.Join.Spare;
        for (int i = 0; i < joints.Count; ++i)
        {
            TemplateJoint joint = joints[i];
            if (joint.Target == TowerJoints.MobBridge && segment.HasMobBridge)
                AddMobBridge(joint);
            if (joint.Target != TowerJoints.Bridge || !segment.HasWings)
                continue;
            if (!segment.IsLast)
                _wings.Extend(joint, new WingPlan(true, false, segment.Depth));
            else if (i == GalleryJoint && _random.NextInt(GalleryOdds) == 0)
                AddGallery(joint);
        }
    }

    private void AddMobBridge(TemplateJoint joint)
    {
        TemplateJoint turned = _random.NextBoolean() ? joint : joint with { Top = joint.Top.GetOpposite() };
        if (JoinedTemplate.Find(TowerPools.Get("mob_bridge").Pick(_random), turned, TowerJoints.MobBridge, _random) is
            { } join)
            _layout.Add(new TowerPart(join, PartRole.Plain,
                _random.NextBoolean() ? TowerMasonry.SwappedMobBridge : TowerMasonry.MobBridge));
    }

    private void AddGallery(TemplateJoint joint)
    {
        if (JoinedTemplate.Find(TowerPools.Get("gallery").Pick(_random), joint, TowerJoints.CentralBridge, _random) is
            not { } join)
            return;
        var gallery = new MagicGallery(join);
        _layout.Add(gallery);
        bool isOdd = (Math.Min(gallery.Box.GetXSpan(), gallery.Box.GetZSpan()) & 1) == 1;
        foreach (TemplateJoint spare in join.Spare)
        {
            if (spare.Target == TowerJoints.Roof)
                _wings.Rooms.TryRoof(TowerPools.Get(isOdd ? "gallery_odd" : "gallery_even").Pick(_random),
                    RoomPlanner.TurnRoof(spare, join), true);
        }
    }

    private void AddPart(string template, TemplateJoint joint, string name, PartRole role)
    {
        if (JoinedTemplate.Find(template, joint, name, _random) is { } join)
            _layout.Add(new TowerPart(join, role, TowerMasonry.Aged));
    }
}
