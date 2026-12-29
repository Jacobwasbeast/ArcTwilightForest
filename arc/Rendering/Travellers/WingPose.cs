using System;
using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Rendering.Travellers;

internal sealed class WingPose
{
    private const float FullTurn = 2.0f * MathF.PI;

    private float _phase = System.Random.Shared.NextSingle() * FullTurn;
    private float _age;

    internal float Lift { get; private set; }
    internal float RightTurn { get; private set; }
    internal float LeftTurn { get; private set; }
    internal float Roll { get; private set; }

    internal void Move(WingBeat beat, float age)
    {
        float passed = Math.Max(0.0f, age - _age);
        _age = age;
        float swing = 0.0f;
        if (beat.PhaseTicks > 0.0f)
        {
            _phase = (_phase + passed / beat.PhaseTicks) % FullTurn;
            swing = Mth.Sin(_phase) / beat.SwingDivisor;
        }

        float kept = MathF.Exp(-passed / beat.EaseTicks);
        Lift = Ease(Lift, beat.Lift + swing, kept);
        RightTurn = Ease(RightTurn, beat.RightTurn + swing, kept);
        LeftTurn = Ease(LeftTurn, beat.IsSideways ? beat.LeftTurn + swing : -beat.RightTurn - swing, kept);
        Roll = Ease(Roll, beat.Roll + swing, kept);
    }

    private static float Ease(float value, float target, float kept) => target - (target - value) * kept;
}
