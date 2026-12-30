namespace ArcTwilightForest.Landmarks.Labyrinths;

internal static class RoomKinds
{
    private static readonly RoomKind s_empty = new();
    private static readonly RoomKind s_exit = new() { Decorate = Rooms.BuildExit };
    private static readonly RoomKind s_collapse = new() { Decorate = Rooms.BuildCollapse };
    private static readonly RoomKind s_fountain = new() { Decorate = Rooms.BuildFountain };
    private static readonly RoomKind s_guards = new() { Decorate = Rooms.BuildGuards };
    private static readonly RoomKind s_mushrooms = new() { Decorate = MushroomRooms.BuildGarden, IsStraight = true };

    private static readonly RoomKind s_boss = new()
    {
        Decorate = MushroomRooms.BuildLair, HasFloor = false, IsSealed = true, SpawnList = Nooks.Unpeopled
    };

    private static readonly RoomKind s_vault = new()
    {
        Decorate = Rooms.BuildVault, HasFloor = false, HasGates = false, SpawnList = Nooks.Unpeopled
    };

    internal static RoomKind Pick(int index, bool isDeep) => index switch
    {
        0 => s_empty,
        1 => isDeep ? s_boss : s_exit,
        2 or 3 => isDeep ? s_mushrooms : s_collapse,
        4 => isDeep ? s_vault : s_fountain,
        _ => s_guards
    };
}
