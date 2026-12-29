using ConsolesForever.Client.Models;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Packs;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Armour;

internal class ForestArmourModel : HumanoidModel
{
    internal ForestArmourModel(float grow) : base(new ModelDefinition(), grow, true)
    {
    }

    public override void SetupAnim(float limbSwing, float limbSwingAmount, float ageInTicks, float netHeadYaw,
        float headPitch, float scale, Entity entity, SkinAdjustments skinAdjustments)
    {
        if (entity is ArmorStand stand)
            StandPose.Apply(this, stand);
        else
            base.SetupAnim(limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, entity,
                skinAdjustments);
    }

    protected ModelPart AddPiece(ModelPart parent, PieceBox box, float grow, PiecePose pose)
    {
        ModelPart piece = CreateModelPart(true, box.U, box.V);
        piece.Mirrored = box.IsMirrored;
        piece.AddBox(box.X, box.Y, box.Z, box.Width, box.Height, box.Depth, grow);
        piece.SetPos(pose.X, pose.Y, pose.Z);
        piece.XRot = pose.XTurn * Mth.DegToRad;
        piece.YRot = pose.YTurn * Mth.DegToRad;
        piece.ZRot = pose.ZTurn * Mth.DegToRad;
        parent.AddChild(piece);
        return piece;
    }

    protected static void Reshape(ModelPart part, float x, float y, float z, int width, int height, int depth,
        float grow)
    {
        part.Cubes.Clear();
        part.AddBox(x, y, z, width, height, depth, grow);
    }
}
