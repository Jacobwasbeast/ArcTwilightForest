using System;
using ConsolesForever.Core;

namespace ArcTwilightForest.Trees;

internal struct VoxelLine
{
    private readonly BlockPos _step;
    private readonly BlockPos _doubled;
    private readonly int _longest;
    private readonly DirectionAxis _axis;
    private int _firstError;
    private int _secondError;
    private int _index;

    internal VoxelLine(BlockPos from, BlockPos to)
    {
        BlockPos span = to.Subtract(from);
        int x = Math.Abs(span.X);
        int y = Math.Abs(span.Y);
        int z = Math.Abs(span.Z);
        _step = new BlockPos(span.X < 0 ? -1 : 1, span.Y < 0 ? -1 : 1, span.Z < 0 ? -1 : 1);
        _doubled = new BlockPos(2 * x, 2 * y, 2 * z);
        _longest = Math.Max(x, Math.Max(y, z));
        _axis = x == _longest ? DirectionAxis.X : y == _longest ? DirectionAxis.Y : DirectionAxis.Z;
        _firstError = (_axis == DirectionAxis.Y ? _doubled.X : _doubled.Y) - _longest;
        _secondError = (_axis == DirectionAxis.Z ? _doubled.X : _doubled.Z) - _longest;
        _index = -1;
        Current = from;
    }

    internal BlockPos Current { get; private set; }

    internal bool MoveNext()
    {
        if (++_index > _longest)
            return false;
        if (_index != 0)
            Advance();
        return true;
    }

    private void Advance()
    {
        bool first = _firstError > 0;
        bool second = _secondError > 0;
        if (first)
            _firstError -= 2 * _longest;
        if (second)
            _secondError -= 2 * _longest;
        if (_axis == DirectionAxis.X)
        {
            Current = Move(true, first, second);
            _firstError += _doubled.Y;
            _secondError += _doubled.Z;
        }
        else if (_axis == DirectionAxis.Y)
        {
            Current = Move(first, true, second);
            _firstError += _doubled.X;
            _secondError += _doubled.Z;
        }
        else
        {
            Current = Move(second, first, true);
            _firstError += _doubled.Y;
            _secondError += _doubled.X;
        }
    }

    private readonly BlockPos Move(bool x, bool y, bool z)
    {
        return Current.Offset(x ? _step.X : 0, y ? _step.Y : 0, z ? _step.Z : 0);
    }
}
