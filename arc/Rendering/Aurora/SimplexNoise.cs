using ConsolesForever.Core;

namespace ArcTwilightForest.Rendering.Aurora;

internal static class SimplexNoise
{
    private const int TableSize = 256;
    private const int TableMask = TableSize - 1;
    private const int GradientCount = 12;
    private const float Skew = 1.0f / 3.0f;
    private const float Unskew = 1.0f / 6.0f;
    private const float Falloff = 0.6f;
    private const float Scale = 32.0f;

    private static readonly byte[] s_order =
    {
        151, 160, 137, 91, 90, 15, 131, 13, 201, 95, 96, 53, 194, 233, 7, 225, 140, 36, 103, 30, 69, 142, 8, 99, 37,
        240, 21, 10, 23, 190, 6, 148, 247, 120, 234, 75, 0, 26, 197, 62, 94, 252, 219, 203, 117, 35, 11, 32, 57,
        177, 33, 88, 237, 149, 56, 87, 174, 20, 125, 136, 171, 168, 68, 175, 74, 165, 71, 134, 139, 48, 27, 166, 77,
        146, 158, 231, 83, 111, 229, 122, 60, 211, 133, 230, 220, 105, 92, 41, 55, 46, 245, 40, 244, 102, 143, 54,
        65, 25, 63, 161, 1, 216, 80, 73, 209, 76, 132, 187, 208, 89, 18, 169, 200, 196, 135, 130, 116, 188, 159, 86,
        164, 100, 109, 198, 173, 186, 3, 64, 52, 217, 226, 250, 124, 123, 5, 202, 38, 147, 118, 126, 255, 82, 85,
        212, 207, 206, 59, 227, 47, 16, 58, 17, 182, 189, 28, 42, 223, 183, 170, 213, 119, 248, 152, 2, 44, 154,
        163, 70, 221, 153, 101, 155, 167, 43, 172, 9, 129, 22, 39, 253, 19, 98, 108, 110, 79, 113, 224, 232, 178,
        185, 112, 104, 218, 246, 97, 228, 251, 34, 242, 193, 238, 210, 144, 12, 191, 179, 162, 241, 81, 51, 145,
        235, 249, 14, 239, 107, 49, 192, 214, 31, 181, 199, 106, 157, 184, 84, 204, 176, 115, 121, 50, 45, 127, 4,
        150, 254, 138, 236, 205, 93, 222, 114, 67, 29, 24, 72, 243, 141, 128, 195, 78, 66, 215, 61, 156, 180
    };

    private static readonly sbyte[] s_gradients =
    {
        1, 1, 0, -1, 1, 0, 1, -1, 0, -1, -1, 0, 1, 0, 1, -1, 0, 1, 1, 0, -1, -1, 0, -1, 0, 1, 1, 0, -1, 1, 0, 1, -1, 0,
        -1, -1
    };

    internal static float Ripple(int octaves, float size, BlockPos pos, float least, float most, float frequency)
    {
        float range = most - least;
        return System.Math.Abs(Sum(octaves, size, pos) * frequency % (2.0f * range) - range) + least;
    }

    internal static int PickVariant(BlockPos pos, int count)
    {
        const int Octaves = 3;
        const float Size = 48.0f;
        const float Bands = 120.0f;
        return (int)(Sum(Octaves, Size, pos) / Octaves * Bands % count);
    }

    private static float Sum(int octaves, float size, BlockPos pos)
    {
        float sum = 0.0f;
        for (int i = octaves; i > 0; --i)
            sum += (Sample(pos.X / size + i, pos.Y / size + i, pos.Z / size + i) + 1.0f) * 0.5f;
        return sum;
    }

    private static float Sample(float x, float y, float z)
    {
        float skewed = (x + y + z) * Skew;
        int i = Floor(x + skewed);
        int j = Floor(y + skewed);
        int k = Floor(z + skewed);
        float unskewed = (i + j + k) * Unskew;
        x -= i - unskewed;
        y -= j - unskewed;
        z -= k - unskewed;
        bool xy = x >= y;
        bool yz = y >= z;
        bool xz = x >= z;
        int firstX = xy && (yz || xz) ? 1 : 0;
        int firstY = !xy && yz ? 1 : 0;
        int firstZ = 1 - firstX - firstY;
        int lastX = xy || yz && xz ? 1 : 0;
        int lastY = xy && !yz ? 0 : !xy || yz ? 1 : 0;
        int lastZ = 2 - lastX - lastY;
        return Scale * (Corner(x, y, z, i, j, k)
                        + Corner(x - firstX + Unskew, y - firstY + Unskew, z - firstZ + Unskew, i + firstX, j + firstY,
                            k + firstZ)
                        + Corner(x - lastX + 2.0f * Unskew, y - lastY + 2.0f * Unskew, z - lastZ + 2.0f * Unskew,
                            i + lastX, j + lastY, k + lastZ)
                        + Corner(x - 1.0f + 3.0f * Unskew, y - 1.0f + 3.0f * Unskew, z - 1.0f + 3.0f * Unskew, i + 1,
                            j + 1, k + 1));
    }

    private static float Corner(float x, float y, float z, int i, int j, int k)
    {
        float fade = Falloff - x * x - y * y - z * z;
        if (fade < 0.0f)
            return 0.0f;
        int gradient = Mix(i, Mix(j, s_order[k & TableMask])) % GradientCount * 3;
        fade *= fade;
        return fade * fade * (s_gradients[gradient] * x + s_gradients[gradient + 1] * y
                              + s_gradients[gradient + 2] * z);
    }

    private static int Mix(int index, int previous) => s_order[(index & TableMask) + previous & TableMask];

    private static int Floor(float value)
    {
        int whole = (int)value;
        return value < whole ? whole - 1 : whole;
    }
}
