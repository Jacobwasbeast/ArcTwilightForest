namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

internal enum HeadState : byte
{
    Idle,
    BiteBeginning,
    BiteReady,
    Biting,
    BiteEnding,
    FlameBeginning,
    Flaming,
    FlameEnding,
    MortarBeginning,
    MortarShooting,
    MortarEnding,
    Dying,
    Dead,
    Cooldown,
    Born,
    RoarStart,
    Roaring
}
