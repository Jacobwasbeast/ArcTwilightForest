using System;
using ArcTwilightForest.Notices;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus;

namespace ArcTwilightForest.Jars;

public sealed class MasonJarBlock : JarBlock
{
    private const float LowestPitch = 0.7f;
    private const float PitchRange = 0.5f;

    internal MasonJarBlock(Block defaultLid) : base(defaultLid)
    {
        DerivedInit();
        RegisterDefaultState(GetBlockState(0));
    }

    private static IntegerProperty Light { get; } = (IntegerProperty)IntegerProperty.Create("light", 0, 15);

    public override BlockEntity NewBlockEntity(Level level, int data) => TwilightJars.MasonJarType.Instantiate();

    public override int GetLightEmission(BlockState state) => state.GetValue(Light);

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return AbstractContainerMenu.GetRedstoneSignalFromBlockEntity(level.GetBlockEntity(pos));
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (level.IsClientSide || level.GetBlockEntity(pos) is not MasonJarBlockEntity jar)
            return;
        jar.Face(placer);
        jar.SetChanged();
    }

    public override BlockState GetBlockState(int data) => StateDefinition.Any().SetValue(Light, data);

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Light);

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Light }, 1);
    }

    internal static void Shine(Level level, BlockPos pos, ItemInstance stored)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not MasonJarBlock)
            return;
        int light = stored.GetItem() is BlockItem item
            ? item.Block.GetLightEmission(item.Block.DefaultBlockState)
            : 0;
        if (state.GetValue(Light) != light)
            level.SetBlockAndUpdate(pos, state.SetValue(Light, light));
    }

    private protected override bool UseContents(Level level, BlockPos pos, Player player, InteractionHand hand,
        JarBlockEntity jar)
    {
        if (level.IsClientSide)
            return true;
        var container = (MasonJarBlockEntity)jar;
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty())
            return Take(level, pos, player, hand, container);
        int room = container.GetRoomFor(held);
        if (room == 0)
            return Shake(level, pos, jar);
        int moved = Math.Min(room, held.GetCount());
        float share = (float)moved / held.GetMaxStackSize();
        container.Face(player);
        container.Add(held, moved);
        if (!player.Abilities.Instabuild)
            held.Shrink(moved);
        Play(level, pos, TwilightSounds.JarInsert, LowestPitch + PitchRange * share);
        jar.StartWobble(JarWobble.Nod);
        return true;
    }

    private static bool Take(Level level, BlockPos pos, Player player, InteractionHand hand, MasonJarBlockEntity jar)
    {
        ItemInstance stored = jar.GetItem(0);
        if (stored.IsEmpty())
            return Shake(level, pos, jar);
        if (player.IsSneaking())
        {
            PlayerNotice.Show(player, stored);
            return Shake(level, pos, jar);
        }

        player.SetItemInHand(hand, jar.RemoveItem(0, stored.GetCount()));
        Play(level, pos, TwilightSounds.JarRemove, 1.0f);
        jar.StartWobble(JarWobble.Shake);
        return true;
    }
}
