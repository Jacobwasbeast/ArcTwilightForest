using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using ConsolesForever.Core;
using ConsolesForever.Levels.Generation.Structures.Templates;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Io;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.Templates;

internal sealed class ForestTemplate
{
    private const string FloodedTag = "flooded";
    private const string LootTag = "final_loot";
    private const string LootTableTag = "LootTable";
    private const string MarkerTag = "metadata";

    private readonly StructureTemplate _source = new();
    private readonly List<TemplateBlock> _blocks = new();
    private readonly List<TemplateMarker> _markers = new();

    internal ForestTemplate(byte[] file)
    {
        _source.Load(NbtIo.ReadCompressed(new ByteArrayInputStream(Unzip(file))));
        foreach (PaletteBlock block in _source.JavaPalettes[0])
            Read(block);
        _source.BlockInfos.Clear();
        _source.ClearJavaPalettes();
    }

    internal BlockPos Size => _source.Size;
    internal IReadOnlyList<TemplateBlock> Blocks => _blocks;
    internal IReadOnlyList<TemplateMarker> Markers => _markers;

    internal BoundingBox GetBox(BlockPos corner, JavaPlacement placement) => _source.GetBoundingBox(corner, placement);

    private static byte[] Unzip(byte[] file)
    {
        using var packed = new GZipStream(new MemoryStream(file), CompressionMode.Decompress);
        using var plain = new MemoryStream();
        packed.CopyTo(plain);
        return plain.ToArray();
    }

    private void Read(PaletteBlock block)
    {
        if (block.Jigsaw >= 0)
            ReadJoint(block.Pos, _source.Jigsaws[block.Jigsaw]);
        else if (block.State.GetBlock() == GameBlocks.StructureBlock)
            _markers.Add(new TemplateMarker(block.Nbt.GetString(MarkerTag), block.Pos));
        else if (block.Nbt != null && block.Nbt.Contains(FloodedTag))
            _blocks.Add(new TemplateBlock(block.Pos, block.State, null, true));
        else
            _blocks.Add(new TemplateBlock(block.Pos, block.State, block.Nbt, false));
    }

    private void ReadJoint(BlockPos pos, StructureTemplateJigsaw joint)
    {
        if (joint.FinalState == null)
            return;
        CompoundTag data = null;
        if (joint.Nbt.Contains(LootTag))
        {
            data = new CompoundTag();
            data.PutString(LootTableTag, joint.Nbt.GetString(LootTag));
        }

        _blocks.Add(new TemplateBlock(pos, joint.FinalState, data, false));
    }
}
