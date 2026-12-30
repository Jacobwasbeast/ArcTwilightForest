using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Goals;
using ConsolesForever.Items;

namespace ArcTwilightForest.Mobs.Animals;

internal sealed class FollowWoolGoal : TemptGoal
{
    private readonly QuestRam _ram;

    internal FollowWoolGoal(QuestRam ram) : base(ram, 1.0, System.Array.Empty<Item>(), false) => _ram = ram;

    public override string GetName() => "FollowWool";

    public override bool CanUse()
    {
        Items = RamQuest.Wool;
        return base.CanUse() && Player.LockRef() is { } player &&
               (_ram.Wants(player.GetMainHandItem()) || _ram.Wants(player.GetOffhandItem()));
    }
}
