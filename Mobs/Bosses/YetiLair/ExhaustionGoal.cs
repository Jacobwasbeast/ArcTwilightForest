using ConsolesForever.Entities.Ai.Goals;

namespace ArcTwilightForest.Mobs.Bosses.YetiLair;

internal sealed class ExhaustionGoal : Goal
{
    private const int Duration = 200;
    private const int PantInterval = 20;
    private const float PantVolume = 4.0f;

    private readonly AlphaYeti _yeti;
    private int _age;

    internal ExhaustionGoal(AlphaYeti yeti)
    {
        _yeti = yeti;
        SetRequiredControlFlags(1 | 4);
    }

    public override string GetName() => "Exhaustion";

    public override bool CanUse() => _yeti.IsTired;

    public override bool CanContinueToUse() => _age < Duration;

    public override bool CanInterrupt() => false;

    public override void Start() => _age = 0;

    public override void Stop() => _yeti.IsTired = false;

    public override void Tick()
    {
        if (++_age % PantInterval == 0)
            _yeti.PlaySound(YetiLairSounds.Pant, PantVolume, _yeti.GetVoicePitch());
    }
}
