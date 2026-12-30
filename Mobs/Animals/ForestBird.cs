using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Mobs.Animals;

public abstract class ForestBird : ForestAnimal
{
    private const double Gliding = 0.6;

    private FlapState _flap;

    protected ForestBird(Level level) : base(level)
    {
    }

    internal FlapState Flap => _flap;

    internal virtual bool IsLanded => true;

    public override void AiStep()
    {
        base.AiStep();
        _flap.Tick(OnGround);
        if (!OnGround && Yd < 0.0)
            Yd *= Gliding;
    }

    public override bool MakeStepSound() => false;

    public override bool IsFood(ItemInstance stack) => false;
}
