using System;
using ArcTwilightForest.Paintings;
using ArcTwilightForest.Terrain;
using ConsolesForever.Core;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Paintings;

internal sealed class PaintingViewer
{
    private const float DayLength = 24000.0f;
    private const float ForestTime = 13000.0f;
    private const float HalfTurn = 180.0f;
    private const long LongAgo = -1000L;

    private static long s_lastFlash = LongAgo;

    private readonly Player _player;
    private readonly MagicPaintingEntity _painting;
    private readonly float _tickDelta;
    private readonly float _turn;
    private readonly float _tilt;

    internal PaintingViewer(Player player, MagicPaintingEntity painting, float tickDelta)
    {
        _player = player;
        _painting = painting;
        _tickDelta = tickDelta;
        Vec3 eye = player.GetEyePosition(tickDelta);
        double x = eye.X - painting.X + painting.Direction.StepX;
        double y = eye.Y - painting.Y;
        double z = eye.Z - painting.Z + painting.Direction.StepZ;
        _turn = Mth.WrapDegrees((float)(Math.Atan2(z, x) * HalfTurn / Math.PI) - HalfTurn / 2.0f - painting.YRot);
        _tilt = Mth.WrapDegrees((float)-(Math.Atan2(y, Math.Sqrt(x * x + z * z)) * HalfTurn / Math.PI));
        if (painting.Level.SkyFlashTime > 0)
            s_lastFlash = painting.Level.GetGameTime();
    }

    private float Age => _painting.TickCount + _tickDelta;

    internal float DriftSideways(PaintingLayer layer, float room)
    {
        if (layer.DriftsWithTime)
            return Age * layer.DriftSpeed % (room * 2.0f);
        return room + Math.Clamp(_turn * layer.DriftSpeed * room, -room, room);
    }

    internal float DriftUp(PaintingLayer layer, float room)
    {
        if (layer.DriftsWithTime)
            return room * 2.0f - Age * layer.DriftSpeed % (room * 2.0f);
        return room - Math.Clamp(_tilt * layer.DriftSpeed * room, -room, room);
    }

    internal float GetOpacity(PaintingFade fade)
    {
        if (fade == null)
            return 1.0f;
        float opacity = Math.Clamp(Measure(fade), 0.0f, 1.0f);
        if (fade.Kind is not (PaintingFadeKind.Lightning or PaintingFadeKind.Wave))
            opacity = MathF.Pow(opacity, fade.Speed);
        if (fade.IsInverted)
            opacity = 1.0f - opacity;
        return opacity * (fade.Most - fade.Least) + fade.Least;
    }

    private static float Spread(float value, PaintingFade fade) => (value - fade.From) / (fade.To - fade.From);

    private float Measure(PaintingFade fade)
    {
        switch (fade.Kind)
        {
            case PaintingFadeKind.Distance:
                return Spread((float)Math.Sqrt(_player.DistanceToSqr(_painting)), fade);
            case PaintingFadeKind.Lightning:
                float left = 1.0f - (_painting.Level.GetGameTime() - s_lastFlash - _tickDelta) * fade.Speed;
                return left > 0.0f ? left * left : 0.0f;
            case PaintingFadeKind.DayTime:
                return MeasureDay(fade);
            case PaintingFadeKind.Wave:
                return MathF.Sin(Age * fade.Speed) * 0.5f + 0.5f;
            case PaintingFadeKind.HeldItem:
                return IsNamed(_player.GetMainHandItem(), fade.ItemName) ||
                       IsNamed(_player.GetOffhandItem(), fade.ItemName)
                    ? 1.0f
                    : 0.0f;
            default:
                return HasHarmfulEffect() ? 1.0f : 0.0f;
        }
    }

    private float MeasureDay(PaintingFade fade)
    {
        Level level = _painting.Level;
        float time = level.Dimension is TwilightDimension
            ? ForestTime
            : level.GetDayTime() % (long)DayLength + _tickDelta;
        float end = fade.To < fade.From ? fade.To + DayLength : fade.To;
        if (time < fade.From && end > DayLength)
            time += DayLength;
        return 1.0f - MathF.Abs((time - fade.From) / (end - fade.From) - 0.5f) * 2.0f;
    }

    private bool HasHarmfulEffect()
    {
        foreach (MobEffectInstance effect in _player.GetActiveEffects())
            if (effect.Effect.Harmful)
                return true;
        return false;
    }

    private static bool IsNamed(ItemInstance stack, string name) =>
        !stack.IsEmpty() && Item.ItemRegistry.GetKey(stack.GetItem()).ToString() == name;
}
