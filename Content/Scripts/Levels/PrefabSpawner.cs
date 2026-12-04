using FinalTermProject.Content.Scripts.Grid;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableMap;

namespace FinalTermProject.Content.Scripts.Levels;

// NeoGameLib 0.4.5 can only build prefabs through a map, so spawning one at runtime builds a tiny map holding just that one object. fuck you past me
public static class PrefabSpawner
{
    public const string DungeonLibrary = "dungeon";

    public static NeoObject Spawn(NeoWorld world, string prefab, Vector2 position, string library = DungeonLibrary)
    {
        NeoMap map = new()
        {
            Libraries = { library },
            Objects = { new NeoMapObject { Name = prefab, Prefab = prefab, Position = position } }
        };
        
        NeoObject spawned = NeoMap.FromJson(map.ToJson()).Build(world)[0];

        world.FindComponent<GridComponent>()?.Track(spawned);
        return spawned;
    }
}
