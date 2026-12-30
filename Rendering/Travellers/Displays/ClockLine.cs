using System;
using System.Globalization;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Terrain;
using ConsolesForever.Client.Players;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Rendering.Travellers.Displays;

internal sealed class ClockLine : DisplayLine
{
    private const string UnknownKey = "travellers_gear.modifier.twilightforest.item_display.clock.unknown";
    private const long DayLength = 24000;
    private const long Morning = 6000;
    private const int MinutesPerDay = 1440;
    private const int MinutesPerHour = 60;
    private const int HoursPerHalfDay = 12;
    private const int NoTime = -1;
    private const int Unset = -2;
    private const long DayStart = 501;
    private const long SunsetStart = 12500;
    private const long NightStart = 14000;
    private const long SunriseStart = 22000;
    private const int Sunrise = 0;
    private const int Day = 1;
    private const int Sunset = 2;
    private const int Night = 3;

    private static readonly bool s_isFullDay = CultureInfo.CurrentCulture.Name.Length == 0 ||
                                               CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern.Contains('H');

    private int _minute = Unset;

    internal ClockLine() : base("time", 2, 2)
    {
    }

    protected override bool HasChanged(LocalPlayer player)
    {
        int minute = HasIcon(player)
            ? (int)((FindTime(player.Level) + Morning) % DayLength * MinutesPerDay / DayLength)
            : NoTime;
        if (minute == _minute)
            return false;
        _minute = minute;
        return true;
    }

    protected override string Describe(LocalPlayer player)
    {
        if (_minute == NoTime)
            return HoverLines.Fill(UnknownKey);
        int hour = _minute / MinutesPerHour;
        int minute = _minute % MinutesPerHour;
        if (s_isFullDay)
            return FormattableString.Invariant($"{hour:00}:{minute:00}");
        int shown = hour % HoursPerHalfDay == 0 ? HoursPerHalfDay : hour % HoursPerHalfDay;
        string half = hour < HoursPerHalfDay ? "AM" : "PM";
        return FormattableString.Invariant($"{shown:00}:{minute:00} {half}");
    }

    protected override bool HasIcon(LocalPlayer player) => player.Level.Dimension.IsNaturalDimension();

    protected override int GetIcon(LocalPlayer player) => FindTime(player.Level) switch
    {
        < DayStart => Sunrise,
        < SunsetStart => Day,
        < NightStart => Sunset,
        < SunriseStart => Night,
        _ => Sunrise
    };

    private static long FindTime(Level level) =>
        level.Dimension.GetDimensionType() == TwilightWorld.Forest
            ? TwilightWorld.ConstantTime
            : level.GetDayTime() % DayLength;
}
