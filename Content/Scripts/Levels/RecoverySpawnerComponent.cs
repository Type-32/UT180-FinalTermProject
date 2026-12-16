using System;
using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Items;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;

namespace FinalTermProject.Content.Scripts.Levels;

public class RecoverySpawnerComponent : NeoComponent
{
    public const string RecoveryTag = "recovery";
    public const int SpawnAtOrBelow = 3;
    private const int MinSteps = 4, MaxSteps = 14;

    private readonly Random _rng = new();
    private float _sparkle;

    public PlayerComponent Player { get; init; }
    public NeoGridComponent Grid { get; init; }

    // fetches packets in level
    public IEnumerable<NeoObject> Packets() => ParentWorld.FindObjectsByTag(RecoveryTag)
        .Where(o => o.TryGetComponent(out CellEventComponent e) && e.IsAttached);

    public override void OnUpdate(GameTime gameTime)
    {
        // packets twinkle now yay
        _sparkle -= (float) gameTime.ElapsedGameTime.TotalSeconds;
        if (_sparkle <= 0f)
        {
            _sparkle = 0.35f;
            VfxComponent vfx = VfxComponent.Of(ParentWorld);
            foreach (NeoObject packet in Packets()) vfx?.Sparkle(packet.Transform.Position, Palette.Blue);
        }

        if (!Player.IsAttached || RunGameMan.Singleton.Energy > SpawnAtOrBelow || Packets().Any()) return;
        SpawnPacket();
    }

    public NeoObject SpawnPacket()
    {
        Dictionary<Point, int> reachable = Grid.Reachable(Player.Body.Cell, MaxSteps);
        HashSet<Point> taken = CellEventComponent.Cells(Grid); // when not on the exit, another packet or loot
        taken.UnionWith(PickupComponent.Cells(Grid));
        List<Point> spots = reachable
            .Where(p => p.Value >= MinSteps && Grid.CanEnter(p.Key) && !taken.Contains(p.Key))
            .Select(p => p.Key)
            .ToList();
        
        if (spots.Count == 0)
        {
            spots = reachable.Keys.Where(c => (c != Player.Body.Cell &&
               Grid.CanEnter(c) &&
               !taken.Contains(c)
            )).ToList();
        }
        
        if (spots.Count == 0) 
            return null;

        Point cell = spots[_rng.Next(spots.Count)];
        VfxComponent.Of(ParentWorld)?.Burst(Grid.CellToWorld(cell), Palette.Blue, count: 14, speed: 110f, size: 2f, gravity: -30f);
        return Grid.Spawn(Prefabs.Dungeon, Prefabs.Recovery, cell);
    }
}
