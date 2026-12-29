using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcTwilightForest.Jars;

public abstract class CritterJarBlock : JarBlock
{
    private readonly Block _critter;

    protected CritterJarBlock(Block critter, Block defaultLid) : base(defaultLid) => _critter = critter;

    public sealed override BlockEntity NewBlockEntity(Level level, int data) => TwilightJars.JarType.Instantiate();

    private protected sealed override bool UseContents(Level level, BlockPos pos, Player player, InteractionHand hand,
        JarBlockEntity jar)
    {
        if (!player.GetMainHandItem().IsEmpty() || !player.GetOffhandItem().IsEmpty())
            return false;
        if (!player.IsSneaking())
            return Shake(level, pos, jar);
        if (level.IsClientSide)
            return true;
        ItemInstance empty = JarContents.MakeJar(TwilightJars.MasonJar, jar.Lid);
        level.RemoveBlock(pos);
        PopResource(level, pos, new ItemInstance(_critter));
        PopResource(level, pos, empty);
        return true;
    }
}
