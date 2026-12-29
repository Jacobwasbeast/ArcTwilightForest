using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcTwilightForest.Mobs.Bosses.HydraLair;

public sealed class HydraFlesh : HydraPart
{
    private readonly Hydra _hydra;

    internal HydraFlesh(Hydra hydra, HydraHead head, string name, float size) : base(hydra, name, size, size)
    {
        _hydra = hydra;
        Head = head;
    }

    internal HydraHead Head { get; }

    public override bool Interact(Player player, InteractionHand hand)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() != Items.NameTag || !held.HasCustomHoverName())
            return base.Interact(player, hand);
        if (!Level.IsClientSide && !Head.IsDead)
        {
            _hydra.NameHead(Head, held.GetHoverName());
            held.Shrink(1);
        }

        return true;
    }
}
