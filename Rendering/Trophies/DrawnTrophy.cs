using ArcTwilightForest.Trophies;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Trophies;

internal sealed class DrawnTrophy
{
    private const float DegreesPerTurn = 360.0f / 16.0f;
    private const float HalfTurn = 180.0f;
    private const float WallShift = 0.249f;
    private const float WallLift = 0.25f;
    private const float IconMouth = 0.35f;
    private const float WallMouth = 0.5f;
    private const float IconPitch = 30.0f;
    private const float FullTurn = 360.0f;

    private readonly TrophyKind _kind;
    private readonly TrophyModel _model;
    private readonly IconPlate _plate;
    private readonly float _iconLift;

    internal DrawnTrophy(TrophyKind kind, TrophyModel model, IconPlate plate, float iconLift)
    {
        _kind = kind;
        _model = model;
        _plate = plate;
        _iconLift = iconLift;
    }

    internal void DrawBlock(BlockState state, float x, float y, float z, float time)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x, y, z);
        if (state.GetBlock() is WallTrophyBlock)
        {
            Direction side = state.GetValue(HorizontalDirectionalBlock.Facing);
            Draw(_kind.IsFloating ? null : side, (2 + side.Data2D) * 4 * DegreesPerTurn, WallMouth,
                TransformType.None, time);
        }
        else
        {
            Draw(null, state.GetValue(SkullBlock.Rotation) * DegreesPerTurn, 0.0f, TransformType.None, time);
        }

        GlStateManager.PopMatrix();
    }

    internal void DrawItem(TransformType place)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        float time = minecraft.Level == null ? 0.0f : minecraft.Level.GetGameTime() % (long)FullTurn;
        GlStateManager.PushMatrix();
        if (place == TransformType.GUI)
        {
            _plate.Draw();
            GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
            GlStateManager.Rotatef(IconPitch, 1.0f, 0.0f, 0.0f);
            GlStateManager.Rotatef(-time, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(-0.5f, _iconLift - 0.5f, -0.5f);
        }

        Draw(null, HalfTurn, place == TransformType.GUI ? IconMouth : 0.0f, place, time);
        GlStateManager.PopMatrix();
        minecraft.Textures.BindTexture(Textures.BlocksLocation);
    }

    private void Draw(Direction side, float turn, float mouth, TransformType place, float time)
    {
        if (side == null)
            GlStateManager.Translatef(0.5f, 0.0f, 0.5f);
        else
            GlStateManager.Translatef(0.5f - side.StepX * WallShift, WallLift, 0.5f - side.StepZ * WallShift);
        GlStateManager.EnableRescaleNormal();
        GlStateManager.Scalef(-1.0f, -1.0f, 1.0f);
        GlStateManager.DisableCull();
        _model.Draw(turn, mouth, place, time);
        GlStateManager.EnableCull();
    }
}
