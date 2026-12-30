using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Mobs.Monsters;

internal sealed class RedcapLightTntGoal : RedcapGoal
{
    private const int Range = 8;
    private const int Delay = 20;
    private const double Reach = 5.76;
    private const float HeadTurn = 30.0f;

    private int _delay;
    private BlockPos _tnt;

    internal RedcapLightTntGoal(Redcap redcap) : base(redcap) => SetRequiredControlFlags(1 | 2);

    public override string GetName() => "RedcapLightTnt";

    public override bool CanUse()
    {
        if (--_delay > 0)
            return false;
        _delay = Delay;
        if (!Griefing.IsAllowed(Redcap.Level) || FindTnt(Range) is not { } tnt)
            return false;
        _tnt = tnt;
        return true;
    }

    public override bool CanContinueToUse() => Redcap.Level.GetBlockState(_tnt).GetBlock() == Blocks.Tnt;

    public override void Start() => Redcap.Hold(GameItems.FlintAndSteel);

    public override void Stop()
    {
        Redcap.GetNavigation().Stop();
        Redcap.HoldPick();
        _delay = Delay;
    }

    public override void Tick()
    {
        Redcap.GetLookControl().SetLookAt(_tnt.X, _tnt.Y, _tnt.Z, HeadTurn, Redcap.GetMaxHeadXRot());
        if (Redcap.DistanceToSqr(_tnt.X, _tnt.Y, _tnt.Z) >= Reach)
        {
            Redcap.GetNavigation().MoveTo(_tnt.X, _tnt.Y, _tnt.Z, 1.0);
            return;
        }

        Redcap.PlayAmbientSound();
        BlockState lit = Redcap.Level.GetBlockState(_tnt).SetValue(TntBlock.Explode, true);
        ((TntBlock)Blocks.Tnt).Destroy(Redcap.Level, _tnt, lit, Redcap);
        Redcap.Level.RemoveBlock(_tnt);
        Redcap.Swing(InteractionHand.MainHand);
        Redcap.GetNavigation().Stop();
    }
}
