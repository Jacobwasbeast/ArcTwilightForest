using ConsolesForever.Util.Math;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal readonly struct HeadPose
{
    internal HeadPose(float pitch, float turn, float length)
    {
        Pitch = pitch;
        Turn = turn;
        Length = length;
    }

    internal float Pitch { get; }
    internal float Turn { get; }
    internal float Length { get; }

    internal HeadPose Mirror() => new(Pitch, -Turn, Length);

    internal static HeadPose Blend(float progress, HeadPose from, HeadPose to) => new(
        Mth.Lerp(from.Pitch, to.Pitch, progress), Mth.Lerp(from.Turn, to.Turn, progress),
        Mth.Lerp(from.Length, to.Length, progress));
}
