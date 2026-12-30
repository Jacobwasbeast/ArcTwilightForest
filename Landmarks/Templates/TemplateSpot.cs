using System;
using System.Collections.Generic;
using ArcTwilightForest.Terrain;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Levels.Generation.Structures.Templates;
using ConsolesForever.Nbt;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class TemplateSpot
{
    private readonly ForestTemplate _template;
    private readonly BlockPos _corner;
    private readonly JavaPlacement _placement;

    internal TemplateSpot(ForestTemplate template, BlockPos corner, Rotation rotation = null, Mirror mirror = null,
        BlockPos pivot = default)
    {
        _template = template;
        _corner = corner;
        _placement = new JavaPlacement(rotation ?? Rotation.None)
        {
            Mirror = mirror ?? Mirror.None,
            RotationPivot = pivot
        };
        Box = template.GetBox(corner, _placement);
    }

    internal BoundingBox Box { get; }
    internal BlockPos Corner => _corner;
    internal bool IsMirrored => _placement.Mirror != Mirror.None;
    internal Rotation Rotation => _placement.Rotation;
    internal IReadOnlyList<TemplateBlock> Blocks => _template.Blocks;

    internal TemplateSpot Join(ForestTemplate template, BlockPos corner) =>
        new(template, corner, Rotation, _placement.Mirror);

    internal Direction Turn(Direction direction) => Rotation.Rotate(_placement.Mirror.Apply(direction));

    internal BlockPos Find(BlockPos pos)
    {
        BlockPos pivot = _placement.RotationPivot;
        BlockPos mirrored = StructureTemplate.Transform(pos, _placement.Mirror, Rotation.None);
        return StructureTemplate.Transform(mirrored.Subtract(pivot), Mirror.None, Rotation).Offset(pivot)
            .Offset(_corner);
    }

    internal TemplateJoint Turn(TemplateJoint joint) => joint with
    {
        Pos = Find(joint.Pos),
        Front = Rotation.Rotate(joint.Front),
        Top = Rotation.Rotate(joint.Top)
    };

    internal void Place(PieceCanvas canvas, BlockChange[] changes)
    {
        foreach (TemplateBlock block in _template.Blocks)
        {
            BlockPos pos = Find(block.Pos);
            if (!canvas.Clip.IsInside(pos))
                continue;
            BlockState state = Change(canvas.Level, pos, block.State, changes);
            if (state == null)
                continue;
            state = state.GetBlock().Mirror(state, _placement.Mirror);
            state = state.GetBlock().Rotate(state, Rotation);
            ChunkEdits.Set(canvas.Level, pos, state);
            if (block.IsFlooded)
                canvas.Level.SetExtraBlock(pos, GameBlocks.Water.DefaultBlockState, Block.UpdateClients, false);
            if (block.Data != null)
                Load(canvas, pos, block.Data, changes);
        }
    }

    internal List<BlockPos> FindBlocks(Predicate<BlockState> isWanted)
    {
        var found = new List<BlockPos>();
        foreach (TemplateBlock block in _template.Blocks)
        {
            if (isWanted(block.State))
                found.Add(Find(block.Pos));
        }

        return found;
    }

    internal IEnumerable<TemplateMarker> FindMarkers(BoundingBox clip)
    {
        foreach (TemplateMarker marker in _template.Markers)
        {
            BlockPos pos = Find(marker.Pos);
            if (clip.IsInside(pos))
                yield return new TemplateMarker(marker.Name, pos);
        }
    }

    private static BlockState Change(Level level, BlockPos pos, BlockState state, BlockChange[] changes)
    {
        foreach (BlockChange change in changes)
        {
            state = change.Change(level, pos, state);
            if (state == null)
                return null;
        }

        return state;
    }

    private void Load(PieceCanvas canvas, BlockPos pos, CompoundTag source, BlockChange[] changes)
    {
        if (canvas.Level.GetBlockEntity(pos) is not { } entity)
            return;
        CompoundTag data = source.Copy();
        data.PutInt("x", pos.X);
        data.PutInt("y", pos.Y);
        data.PutInt("z", pos.Z);
        if (entity is RandomizableLockableContainerBlockEntity)
            data.PutLong("LootTableSeed", canvas.Random.NextLong());
        foreach (BlockChange change in changes)
            change.Adjust(pos, data);
        entity.Load(data);
        entity.Mirror(_placement.Mirror);
        entity.Rotate(Rotation);
        entity.SetChanged();
    }
}
