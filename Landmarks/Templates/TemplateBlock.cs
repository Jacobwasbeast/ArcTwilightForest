using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcTwilightForest.Landmarks.Templates;

internal readonly record struct TemplateBlock(BlockPos Pos, BlockState State, CompoundTag Data, bool IsFlooded);
