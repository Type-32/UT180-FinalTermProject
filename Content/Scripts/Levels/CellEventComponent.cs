using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;
using NeoGameLib.NeoMapping.DurableActions;
using NeoGameLib.NeoMapping.DurableActions.Context;

namespace FinalTermProject.Content.Scripts.Levels;

// a cell that runs map actions when the player steps on it (exit, recovery packet). NeoGameLib's grid has no cell triggers,
// so the floor listens to the grid's OnEntered and asks this for whatever sits on the cell
public class CellEventComponent : NeoComponent
{
    public List<INeoAction> OnEnter { get; set; } = new();

    // the live events on a cell
    public static IEnumerable<CellEventComponent> At(NeoGridComponent grid, Point cell) =>
        grid.ParentWorld.FindComponents<CellEventComponent>()
            .Where(e => e.IsAttached && e.Enabled && grid.WorldToCell(e.ParentTransform.Position) == cell);

    // every cell that has a live event
    public static HashSet<Point> Cells(NeoGridComponent grid) =>
        grid.ParentWorld.FindComponents<CellEventComponent>()
            .Where(e => e.IsAttached && e.Enabled)
            .Select(e => grid.WorldToCell(e.ParentTransform.Position))
            .ToHashSet();

    // run cell's actions in order & stopping them IF one of them unloaded the floor (the exit)
    public static void Fire(NeoGridComponent grid, Point cell, NeoObject arriving)
    {
        foreach (CellEventComponent cellEvent in At(grid, cell).ToList())
        {
            if (!cellEvent.IsAttached) continue;

            NeoActionContext ctx = new(cellEvent.ParentObject, arriving);
            foreach (INeoAction action in cellEvent.OnEnter)
            {
                action.Invoke(ctx);
                if (!grid.IsAttached) return;
            }
        }
    }
}
