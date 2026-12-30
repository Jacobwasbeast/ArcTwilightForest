using System;
using ConsolesForever.Util.Math;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcTwilightForest.Landmarks.FinalCastles;

internal sealed class MuralPattern
{
    private const int BranchTries = 4;
    private const int StemShare = 6;
    private const int BranchShare = 8;

    private readonly Random _random;
    private readonly bool[] _isDrawn;

    internal MuralPattern(int width, int height, Random random)
    {
        Width = width;
        Height = height;
        _random = random;
        _isDrawn = new bool[width * height];
        int middle = width / 2 - 1;
        const int root = 2;
        for (int x = -1; x <= 1; ++x)
        for (int y = -1; y <= 1; ++y)
            Draw(middle + x, root + y);
        DrawTree(middle + 1, root, true, true);
        DrawTree(middle - 1, root, true, false);
        DrawTree(middle, root + 1, false, true);
        for (int y = height - 2; y > height / 3; y -= 2 + random.NextInt(2))
            DrawStripe(y);
    }

    internal int Width { get; }
    internal int Height { get; }

    internal bool IsDrawn(int x, int y) => _isDrawn[x * Height + y];

    private void DrawTree(int x, int y, bool isAcross, bool isForward)
    {
        int share = (isAcross ? Width : Height) / StemShare;
        int length = _random.NextInt(share) + share;
        DrawLine(x, y, length, isAcross, isForward);
        TryDrawBranch(x, y, length, isAcross, isForward, true);
        TryDrawBranch(x, y, length, isAcross, isForward, false);
    }

    private bool TryDrawBranch(int x, int y, int length, bool isAcross, bool isForward, bool isRising)
    {
        int skip = length / 2 + 1 + _random.NextInt(Math.Max(length / 2, 2));
        int share = (isAcross ? Width : Height) / BranchShare;
        int span = _random.NextInt(share) + share;
        int along = isForward ? 1 : -1;
        int aside = isRising ? 2 : -2;
        for (int i = 0; i <= span; ++i)
        {
            int step = (skip - 1 + i) * along;
            int nearX = x + (isAcross ? step : aside);
            int nearY = y + (isAcross ? aside : step);
            if (!IsInside(nearX, nearY) || IsDrawn(nearX, nearY))
                return false;
        }

        int startX = isAcross ? x + skip * along : x;
        int startY = isAcross ? y : y + skip * along;
        DrawLine(startX, startY, 1, !isAcross, isRising);
        startX += isAcross ? 0 : aside;
        startY += isAcross ? aside : 0;
        DrawLine(startX, startY, span, isAcross, isForward);
        if (!IsInside(startX, startY))
            return true;
        Split(startX, startY, span, isAcross, isForward, true);
        Split(startX, startY, span, isAcross, isForward, false);
        return true;
    }

    private void Split(int x, int y, int length, bool isAcross, bool isForward, bool isRising)
    {
        for (int i = 0; i < BranchTries; ++i)
        {
            if (TryDrawBranch(x, y, length, isAcross, isForward, isRising))
                return;
        }
    }

    private void DrawLine(int x, int y, int length, bool isAcross, bool isForward)
    {
        int step = isForward ? 1 : -1;
        for (int i = 0; i <= length && IsInside(x, y); ++i)
        {
            Draw(x, y);
            x += isAcross ? step : 0;
            y += isAcross ? 0 : step;
        }
    }

    private void DrawStripe(int y)
    {
        for (int x = 0; x < Width - 2 && !IsDrawn(x + 1, y) && !IsDrawn(x + 1, y + 1); ++x)
            Draw(x, y);
        for (int x = Width - 1; x > 2 && !IsDrawn(x - 1, y) && !IsDrawn(x - 1, y + 1); --x)
            Draw(x, y);
    }

    private bool IsInside(int x, int y) => x >= 0 && x < Width && y >= 0 && y < Height;

    private void Draw(int x, int y) => _isDrawn[x * Height + y] = true;
}
