using NeoGameLib.NeoMapping.DurablePrefabs;

namespace FinalTermProject.Content.Scripts.Levels;

public static class Prefabs
{
    public const string DungeonLibrary = "dungeon";
    public const string Recovery = "Recovery";

    private static NeoPrefabLibrary _dungeon;
    public static NeoPrefabLibrary Dungeon => _dungeon ??= NeoPrefabLibrary.Load(DungeonLibrary);
}
