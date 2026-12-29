using System;
using ArcTwilightForest.Mobs.Monsters.Tome;
using ArcTwilightForest.Rendering.Shapes;
using ConsolesForever.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Mobs.Tome;

internal sealed class DeathTomeModel : ShapeModel
{
    private const int LoosePageCount = 4;
    private const float Tilt = 0.87266463f;
    private const float LecternTilt = Tilt * 1.35f;
    private const float LecternShift = 1.75f;
    private const float Height = 8.0f;
    private const float QuarterTurn = 90.0f;

    private readonly ModelPart _book;
    private readonly ModelPart _paperStorm;
    private readonly ModelPart _rightCover;
    private readonly ModelPart _leftCover;
    private readonly ModelPart _rightPages;
    private readonly ModelPart _leftPages;
    private readonly ModelPart _rightFlip;
    private readonly ModelPart _leftFlip;
    private readonly ModelPart[] _loosePages = new ModelPart[LoosePageCount];

    internal DeathTomeModel() : base("death_tome", null)
    {
        _book = Part("book");
        _paperStorm = Part("paper_storm");
        _rightCover = Child(_book, "cover_right");
        _leftCover = Child(_book, "cover_left");
        _rightPages = Child(_book, "pages_right");
        _leftPages = Child(_book, "pages_left");
        _rightFlip = Child(_book, "flipping_page_right");
        _leftFlip = Child(_book, "flipping_page_left");
        for (int i = 0; i < LoosePageCount; ++i)
            _loosePages[i] = Child(_paperStorm, "loose_page_" + i);
    }

    public override void PrepareMobModel(LivingEntity entity, float limbSwing, float limbSwingAmount,
        float partialTicks)
    {
        var tome = (DeathTome)entity;
        float time = tome.IsOnLectern ? 0.0f : tome.TickCount + partialTicks;
        _book.ZRot = tome.IsOnLectern ? -LecternTilt : -Tilt;
        _book.X = tome.IsOnLectern ? LecternShift : 0.0f;
        _book.Y = Height - MathF.Sin(time * 0.3f) * 2.0f;
        _paperStorm.YRot = time * Mth.DegToRad + Mth.PI / 2.0f;
        _paperStorm.ZRot = Tilt;
        foreach (ModelPart page in _loosePages)
            page.Show = !tome.IsOnLectern;
        ScatterPages(time);
        OpenBook((MathF.Sin(time * 0.4f) * 0.3f + 1.25f) * (tome.IsOnLectern ? 1.2f : 0.9f),
            tome.Pages.Get(partialTicks));
    }

    public override void Render(Entity entity, float limbSwing, float limbSwingAmount, float ageInTicks,
        float netHeadYaw, float headPitch, float scale, bool useDisplayList)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(QuarterTurn, 0.0f, 1.0f, 0.0f);
        base.Render(entity, limbSwing, limbSwingAmount, ageInTicks, netHeadYaw, headPitch, scale, useDisplayList);
        GlStateManager.PopMatrix();
    }

    private void ScatterPages(float time)
    {
        float swing = MathF.Sin(time / 5.0f) / 3.0f;
        float lean = MathF.Cos(time / 5.0f);
        Turn(_loosePages[0], swing, time / 4.0f, lean / 5.0f);
        Turn(_loosePages[1], swing, time / 3.0f, lean / 4.0f + 2.0f);
        Turn(_loosePages[2], -swing, time / 4.0f, lean / 5.0f - 1.0f);
        Turn(_loosePages[3], -MathF.Sin(time / 2.0f) / 4.0f, time / 4.0f, MathF.Cos(time / 7.0f) / 5.0f);
    }

    private static void Turn(ModelPart page, float x, float y, float z)
    {
        page.XRot = x;
        page.YRot = y;
        page.ZRot = z;
    }

    private void OpenBook(float angle, float page)
    {
        _rightCover.YRot = Mth.PI + angle;
        _leftCover.YRot = -angle;
        _rightPages.YRot = angle;
        _leftPages.YRot = -angle;
        _rightFlip.YRot = angle - angle * 2.0f * GetFlip(page + 0.25f);
        _leftFlip.YRot = angle - angle * 2.0f * GetFlip(page + 0.75f);
        float spread = MathF.Sin(angle);
        _rightPages.X = spread;
        _leftPages.X = spread;
        _rightFlip.X = spread;
        _leftFlip.X = spread;
    }

    private static float GetFlip(float page) =>
        Mth.Clamp((page - MathF.Floor(page)) * 1.6f - 0.3f, 0.0f, 1.0f);
}
