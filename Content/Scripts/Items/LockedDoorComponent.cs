using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;

namespace FinalTermProject.Content.Scripts.Items;

public class LockedDoorComponent : NeoComponent
{
    private bool _open;

    public static LockedDoorComponent At(NeoGridComponent grid, Point cell) => grid.ParentWorld
            .FindComponents<LockedDoorComponent>()
            .FirstOrDefault(d => d.IsAttached && !d._open && grid.WorldToCell(d.ParentTransform.Position) == cell);

    public static bool CanUnlock(NeoGridComponent grid, Point cell) =>
        (RunGameMan.Singleton.Keys > 0 && At(grid, cell) is not null);

    // uses up a key and opens the whole door
    public static bool TryUnlock(NeoGridComponent grid, Point cell)
    {
        if (!CanUnlock(grid, cell)) 
            return false;

        RunGameMan.Singleton.UseKey();
        AudioGameMan.Singleton.Play("door_unlock", pitchJitter: 0f);
        VfxComponent.Of(grid.ParentWorld)?.Text(grid.CellToWorld(cell), "unlocked!", Palette.Peach);

        Queue<Point> todo = new();
        todo.Enqueue(cell);
        while (todo.TryDequeue(out Point next))
        {
            if (At(grid, next) is not { } door) 
                continue;
            
            door.Open(grid, next);
            
            foreach (Point side in NeoGridMath.Four)
            {
                todo.Enqueue(next + side);
            }
        }
        return true;
    }

    // play if walked into it without a key
    public void Rattle()
    {
        VfxComponent vfx = VfxComponent.Of(ParentWorld);
        vfx?.Text(ParentTransform.Position, "need a key", Palette.Peach);
        vfx?.Burst(ParentTransform.Position, Palette.Overlay1, count: 6, speed: 60f, size: 2f);
    }

    private void Open(NeoGridComponent grid, Point cell)
    {
        _open = true;
        grid.SetBlocked(cell, false);
        
        VfxComponent vfx = VfxComponent.Of(ParentWorld);
        vfx?.Burst(ParentTransform.Position, Palette.Peach, count: 18, speed: 150f, size: 3f, life: 0.5f);
        vfx?.Burst(ParentTransform.Position, Palette.Yellow, count: 8, speed: 90f, size: 2f, gravity: -40f);
        
        ParentObject.DestroyToQueue();
    }
}
