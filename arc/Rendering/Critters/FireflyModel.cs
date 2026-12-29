using System;
using ArcTwilightForest.Critters;
using ConsolesForever.Client.Models;
using ConsolesForever.Entities;

namespace ArcTwilightForest.Rendering.Critters;

internal sealed class FireflyModel : CritterModel
{
    private readonly ModelPart _legs;
    private readonly ModelPart _fatBody;
    private readonly ModelPart _skinnyBody;
    private readonly ModelPart _glow;

    internal FireflyModel() : base("firefly-tiny", 64, 32)
    {
        _legs = AddPart(0, 21, -4.0f, 7.9f, -5.0f, 8, 0, 10);
        _fatBody = AddPart(0, 11, -2.0f, 6.0f, -4.0f, 4, 2, 6);
        _skinnyBody = AddPart(0, 0, -1.0f, 6.9f, -5.0f, 2, 1, 8);
        _glow = AddPart(20, 0, -5.0f, 5.9f, -9.0f, 10, 0, 10);
    }

    internal void Draw(FireflyGlow glow, LivingEntity holder, bool useDisplayList)
    {
        _legs.Render(Scale, useDisplayList, false);
        _fatBody.Render(Scale, useDisplayList, false);
        _skinnyBody.Render(Scale, useDisplayList, false);
        if (glow.Strength <= 0.0f)
            return;
        GlowingPass.Begin(Math.Min(1.0f, glow.Strength));
        _glow.Render(Scale, useDisplayList, false);
        GlowingPass.End(holder);
    }
}
