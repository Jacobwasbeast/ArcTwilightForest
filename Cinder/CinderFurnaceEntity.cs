using System;
using Arc.Api.Tags;
using Arc.Api.Util;
using ArcTwilightForest.Sounds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;
using GameBlocks = ConsolesForever.Blocks.Blocks;
using GameItems = ConsolesForever.Items.Items;

namespace ArcTwilightForest.Cinder;

public sealed class CinderFurnaceEntity : FurnaceBlockEntity, ITickable
{
    private const int InputSlot = 0;
    private const int FuelSlot = 1;
    private const int OutputSlot = 2;
    private const int LogsPerSpeed = 2;
    private const int LogsPerItem = 10;
    private const int CoolingRate = 2;
    private const int CharInterval = 5;
    private const int CharPuffs = 2;

    private static readonly Tag<Block> s_logs = TagRegistry.Block(new Identifier("minecraft:logs"));
    private static readonly Tag<Item> s_logItems = TagRegistry.Item(new Identifier("minecraft:logs"));
    private static readonly Tag<Item> s_ores = TagRegistry.Item(new Identifier("c:ores"));

    public override ulong GetType() => TwilightCinders.FurnaceType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CinderFurnaceEntity();
        copy.Load(Save(new CompoundTag()));
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        bool wasLit = IsLit();
        if (wasLit)
            --LitTime;
        if (Level == null || Level.IsClientSide)
            return;
        ItemInstance result = GetRecipes().GetResult(Items[InputSlot]);
        if (!IsLit() && !Items[FuelSlot].IsEmpty() && HasRoom(result))
            BurnFuel();
        if (!IsLit())
            CookingProgress = Math.Max(CookingProgress - CoolingRate, 0);
        else if (HasRoom(result))
            Cook(result);
        else
            CookingProgress = 0;
        if (IsLit() && LitTime % CharInterval == 0)
            CharNearbyLog();
        if (wasLit != IsLit())
            ShowLit();
    }

    private void BurnFuel()
    {
        ItemInstance fuel = Items[FuelSlot];
        LitTime = GetFuelDuration(fuel);
        LitDuration = LitTime;
        if (!IsLit())
            return;
        Item remainder = fuel.GetItem().CraftingRemainingItem;
        fuel.Shrink(1);
        if (fuel.IsEmpty())
            Items.Set(FuelSlot, remainder == null ? ItemInstance.Empty : new ItemInstance(remainder));
        SetChanged();
    }

    private void Cook(ItemInstance result)
    {
        CookingProgress += Multiply(LogsPerSpeed);
        if (CookingProgress < CookingTotalTime)
            return;
        CookingProgress = 0;
        ItemInstance input = Items[InputSlot];
        CookingTotalTime = GetTotalCookTime(input);
        int made = result.GetCount() * (IsBoosted(input) ? Multiply(LogsPerItem) : 1);
        ItemInstance output = Items[OutputSlot];
        if (output.IsEmpty())
        {
            output = result.Copy();
            output.SetCount(made);
            Items.Set(OutputSlot, output);
        }
        else
        {
            output.Grow(made);
        }

        if (input.GetItem() == Item.ByBlock(GameBlocks.WetSponge) && Items[FuelSlot].GetItem() == GameItems.Bucket)
            Items.Set(FuelSlot, new ItemInstance(GameItems.WaterBucket));
        input.Shrink(1);
        SetChanged();
    }

    private bool HasRoom(ItemInstance result)
    {
        if (result.IsEmpty())
            return false;
        ItemInstance output = Items[OutputSlot];
        if (output.IsEmpty())
            return true;
        if (!output.SameItemNotShared(result))
            return false;
        int most = IsBoosted(Items[InputSlot]) ? Math.Max(1, (CountLogs() + LogsPerItem - 1) / LogsPerItem) : 1;
        return output.GetCount() + result.GetCount() * most <=
               Math.Min(GetMaxStackSize(), output.GetMaxStackSize());
    }

    private static bool IsBoosted(ItemInstance input) =>
        s_logItems.Contains(input.GetItem()) || s_ores.Contains(input.GetItem());

    private int Multiply(int share)
    {
        int logs = CountLogs();
        return logs < share ? 1 : logs / share + (Level.Random.NextInt(share) >= logs % share ? 0 : 1);
    }

    private int CountLogs()
    {
        int count = 0;
        for (int x = -1; x <= 1; ++x)
        for (int y = -1; y <= 1; ++y)
        for (int z = -1; z <= 1; ++z)
        {
            if (Level.GetBlock(Pos.Offset(x, y, z)) == TwilightCinders.Log)
                ++count;
        }

        return count;
    }

    private void CharNearbyLog()
    {
        BlockPos pos = Pos.Offset(PickOffset(), PickOffset(), PickOffset());
        BlockState state = Level.GetBlockState(pos);
        if (state.GetBlock() == TwilightCinders.Log || !s_logs.Contains(state.GetBlock()))
            return;
        BlockState charred = TwilightCinders.Log.DefaultBlockState;
        if (state.HasProperty(RotatedPillarBlock.RotatedPillarBlockAxisProperty))
            charred = charred.SetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty,
                state.GetValue(RotatedPillarBlock.RotatedPillarBlockAxisProperty));
        Level.SetBlock(pos, charred, Block.UpdateClients, false);
        for (int i = 0; i < CharPuffs; ++i)
            Level.LevelEvent(null, LevelEvent.ParticlesMobblockSpawn, pos, 0);
        Level.PlaySound(null, pos, SoundEvents.FireAmbient, SoundSource.Blocks, 1.0f, 1.0f, TwilightSounds.Range);
    }

    private int PickOffset() => Level.Random.NextInt(2) - Level.Random.NextInt(2);

    private void ShowLit()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is CinderFurnaceBlock)
            Level.SetBlock(Pos, state.SetValue(AbstractFurnaceBlock.Lit, IsLit()), Block.UpdateAll, false);
        SetChanged();
    }
}
