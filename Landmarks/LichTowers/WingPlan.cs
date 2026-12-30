namespace ArcTwilightForest.Landmarks.LichTowers;

internal readonly record struct WingPlan(bool IsCentral, bool IsOnGround, int Depth, string Room = null,
    int Largest = TowerPools.LargestRoom + 1, bool IsTiny = false);
