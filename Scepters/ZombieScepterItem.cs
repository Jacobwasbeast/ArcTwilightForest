using ArcTwilightForest.Sounds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Scepters;

public sealed class ZombieScepterItem : ScepterItem
{
    private const int Uses = 9;
    private const float BabyChance = 0.1f;

    internal ZombieScepterItem() : base(Uses)
    {
    }

    protected override InteractionResult Cast(Level level, Player player, InteractionHand hand, ItemInstance held)
    {
        if (level.IsClientSide ||
            GetPlayerPOVHitResult(level, player, false) is not { Type: HitResultType.Block } ground)
            return InteractionResult.Success;
        var zombie = new LoyalZombie(level);
        zombie.MoveTo(ground.Location.X, ground.Location.Y, ground.Location.Z, player.YRot, 0.0f);
        if (level.HasBlockCubes(zombie.BoundingBox))
            return InteractionResult.Pass;
        zombie.SpawnAnim();
        zombie.Tame(player);
        zombie.Strengthen();
        if (MysticCrownItem.IsWornBy(player) && level.Random.NextFloat() <= BabyChance)
            zombie.SetBaby(true);
        level.AddEntity(zombie);
        Spend(held, player);
        zombie.PlaySound(TwilightSounds.ZombieCast, 1.0f, 1.0f);
        return InteractionResult.Success;
    }
}
