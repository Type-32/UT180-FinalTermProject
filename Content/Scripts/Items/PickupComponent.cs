using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Levels;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;

namespace FinalTermProject.Content.Scripts.Items;

public class PickupComponent : NeoComponent
{
    private const float SparkleEvery = 0.5f;

    public PickupKind Kind { get; set; }
    public int Amount { get; set; } = 1;
    public bool IsLive => IsAttached && Enabled && !_taken;
    
    private float _sparkle;
    private bool _taken;

    public static IEnumerable<PickupComponent> At(NeoGridComponent grid, Point cell) => grid.ParentWorld
            .FindComponents<PickupComponent>()
            .Where(p => p.IsLive && grid.WorldToCell(p.ParentTransform.Position) == cell);

    public static IEnumerable<PickupComponent> All(NeoWorld world) =>
        world.FindComponents<PickupComponent>().Where(p => p.IsLive);

    public static HashSet<Point> Cells(NeoGridComponent grid) =>
        All(grid.ParentWorld)
            .Select(p => grid.WorldToCell(p.ParentTransform.Position))
            .ToHashSet();

    public static void Collect(NeoGridComponent grid, Point cell)
    {
        foreach (PickupComponent pickup in At(grid, cell).ToList())
        {
            pickup.Take();
        }
    }

    public static PickupComponent Drop(NeoGridComponent grid, Point cell, PickupKind kind, int amount)
    {
        Vector2 at = grid.CellToWorld(cell);
        VfxComponent vfx = VfxComponent.Of(grid.ParentWorld);
        vfx?.Burst(at, Palette.Yellow, count: 12, speed: 120f, size: 2f, life: 0.5f);

        PickupComponent pile = At(grid, cell).FirstOrDefault(p => p.Kind == kind);
        if (pile is not null)
        {
            pile.Amount += amount;
            return pile;
        }

        NeoObject spawned = grid.Spawn(Prefabs.Dungeon, kind.ToString(), cell);
        PickupComponent pickup = spawned.GetComponent<PickupComponent>();
        pickup.Amount = amount;
        return pickup;
    }

    public void Take()
    {
        if (!IsLive) return;
        _taken = true;

        RunGameMan run = RunGameMan.Singleton;
        VfxComponent vfx = VfxComponent.Of(ParentWorld);
        Vector2 at = ParentTransform.Position;
        
        switch (Kind)
        {
            case PickupKind.Gold:
                run.AddGold(Amount);
                AudioGameMan.Singleton.Play("gold_pickup", pitchJitter: 0f);
                vfx?.Burst(at, Palette.Yellow, count: 14, speed: 110f, size: 2f, gravity: -40f);
                vfx?.Text(at, $"+{Amount} gold", Palette.Yellow);
                break;
            case PickupKind.Key:
                run.AddKey(Amount);
                AudioGameMan.Singleton.Play("key_pickup", pitchJitter: 0f);
                vfx?.Burst(at, Palette.Peach, count: 14, speed: 110f, size: 2f, gravity: -40f);
                vfx?.Text(at, "key!", Palette.Peach);
                break;
        }

        ParentObject.DestroyToQueue();
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (!IsLive) return;
        _sparkle -= (float) gameTime.ElapsedGameTime.TotalSeconds;
        
        if (_sparkle > 0f) return;
        _sparkle = SparkleEvery;
        
        VfxComponent.Of(ParentWorld)?.Sparkle(ParentTransform.Position, Kind == PickupKind.Gold ? Palette.Yellow : Palette.Peach);
    }
}
