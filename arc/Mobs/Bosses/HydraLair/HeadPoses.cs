namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal static class HeadPoses
{
    private const int States = 17;
    private const float RoarStretch = 2.0f;

    private static readonly HeadPose s_dead = new(0.0f, 179.0f, 4.0f);

    private static readonly HeadPose[][] s_poses = { MakeFront(), MakeUpper(), MakeMiddle(), MakeLow() };

    private static readonly int[] s_durations =
        { 10, 40, 80, 7, 40, 40, 100, 30, 40, 25, 30, 70, 20, 80, 20, 10, 50 };

    private static readonly HeadState[] s_next =
    {
        HeadState.Idle, HeadState.BiteReady, HeadState.Biting, HeadState.BiteEnding, HeadState.Cooldown,
        HeadState.Flaming, HeadState.FlameEnding, HeadState.Cooldown, HeadState.MortarShooting,
        HeadState.MortarEnding, HeadState.Cooldown, HeadState.Dead, HeadState.Dead, HeadState.Idle,
        HeadState.RoarStart, HeadState.Roaring, HeadState.Idle
    };

    internal static int GetDuration(HeadState state) => s_durations[(int)state];

    internal static HeadState GetNext(HeadState state) => s_next[(int)state];

    internal static HeadPose Get(int head, HeadState state)
    {
        HeadPose pose = s_poses[(head + 1) / 2][(int)state];
        return head > 0 && head % 2 == 0 ? pose.Mirror() : pose;
    }

    internal static float GetMouth(HeadState state) => state switch
    {
        HeadState.FlameBeginning or HeadState.MortarBeginning => 0.75f,
        HeadState.Flaming or HeadState.MortarShooting or HeadState.BiteReady or HeadState.Roaring => 1.0f,
        HeadState.BiteBeginning or HeadState.RoarStart => 0.25f,
        HeadState.Biting => 0.2f,
        _ => 0.0f
    };

    private static HeadPose[] MakeFront()
    {
        HeadPose[] poses = Fill(new HeadPose(60.0f, 0.0f, 7.0f), -20.0f);
        SetShooting(poses, new HeadPose(50.0f, 0.0f, 8.0f), new HeadPose(45.0f, 0.0f, 8.0f));
        poses[(int)HeadState.BiteBeginning] = new HeadPose(-5.0f, 60.0f, 5.0f);
        poses[(int)HeadState.BiteReady] = poses[(int)HeadState.BiteBeginning];
        poses[(int)HeadState.Biting] = new HeadPose(-5.0f, -30.0f, 5.0f);
        return poses;
    }

    private static HeadPose[] MakeUpper()
    {
        HeadPose[] poses = Fill(new HeadPose(10.0f, 60.0f, 9.0f), -20.0f);
        SetShooting(poses, new HeadPose(30.0f, 45.0f, 9.0f), new HeadPose(30.0f, 60.0f, 9.0f));
        poses[(int)HeadState.FlameEnding] = new HeadPose(10.0f, 45.0f, 9.0f);
        poses[(int)HeadState.MortarEnding] = poses[(int)HeadState.FlameEnding];
        poses[(int)HeadState.BiteBeginning] = new HeadPose(-10.0f, 60.0f, 9.0f);
        poses[(int)HeadState.BiteReady] = poses[(int)HeadState.BiteBeginning];
        poses[(int)HeadState.BiteEnding] = poses[(int)HeadState.BiteBeginning];
        poses[(int)HeadState.Biting] = new HeadPose(-10.0f, -30.0f, 5.0f);
        return poses;
    }

    private static HeadPose[] MakeMiddle() => Fill(new HeadPose(50.0f, 90.0f, 8.0f), -20.0f);

    private static HeadPose[] MakeLow() => Fill(new HeadPose(-10.0f, 90.0f, 9.0f), -10.0f);

    private static HeadPose[] Fill(HeadPose rest, float dyingPitch)
    {
        var poses = new HeadPose[States];
        System.Array.Fill(poses, rest);
        poses[(int)HeadState.Dying] = new HeadPose(dyingPitch, rest.Turn, rest.Length);
        poses[(int)HeadState.Dead] = s_dead;
        poses[(int)HeadState.Roaring] = new HeadPose(rest.Pitch, rest.Turn, rest.Length + RoarStretch);
        return poses;
    }

    private static void SetShooting(HeadPose[] poses, HeadPose beginning, HeadPose shooting)
    {
        poses[(int)HeadState.FlameBeginning] = beginning;
        poses[(int)HeadState.MortarBeginning] = beginning;
        poses[(int)HeadState.Flaming] = shooting;
        poses[(int)HeadState.MortarShooting] = shooting;
    }
}
