using ArcTwilightForest.Banisters;
using ArcTwilightForest.Landmarks.Shaping;
using ArcTwilightForest.Landmarks.Templates;
using ConsolesForever.Core;
using GameBlocks = ConsolesForever.Blocks.Blocks;

namespace ArcTwilightForest.Landmarks.LichTowers;

internal class TowerPart : TemplatePiece
{
    private readonly PartRole _role;

    internal TowerPart(JoinedTemplate join, PartRole role, params BlockChange[] changes)
        : this(join, join.Spot.Box, role, changes)
    {
    }

    protected TowerPart(JoinedTemplate join, BoundingBox box, PartRole role, params BlockChange[] changes)
        : base(box, new TemplateLayer(join.Spot, changes))
    {
        Join = join;
        _role = role;
    }

    internal override int Order => _role.Order;
    internal override BeardKind Beard => _role.Beard;
    internal override int GroundDelta => _role.GroundDelta;
    internal override int SpawnList => _role.SpawnList;

    internal bool IsBuried => _role.IsBuried;
    internal JoinedTemplate Join { get; }

    protected static void RemoveBanister(PieceCanvas canvas, BlockPos pos)
    {
        if (canvas.Clip.IsInside(pos) && canvas.Level.GetBlockState(pos).GetBlock() is BanisterBlock)
            canvas.Put(GameBlocks.Air.DefaultBlockState, pos);
    }

    internal int GetRise(TemplateJoint joint) => joint.Pos.Y - Box.Y0;
}
