using System;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;

namespace FinalTermProject.Content.Scripts.Grid;

// gives an object a cell on the floor's grid. the cell changes instantly (that's what the rules read)
public class GridBodyComponent : NeoComponent
{
    private GridComponent _grid;

    public Point Cell { get; internal set; }
    public float Snappiness { get; set; } = 18f;

    public GridComponent Grid
    {
        get
        {
            if (_grid is null)
            {
                _grid = ParentWorld.FindComponent<GridComponent>() ?? throw new InvalidOperationException($"'{ParentObject.Name}' has a GridBodyComponent but its world has no GridComponent");
                Cell = _grid.WorldToCell(ParentTransform.Position);
                _grid.Register(this);
                ParentTransform.Position = _grid.CellToWorld(Cell); // snap onto the cell center IF it was placed off-grid somehow
            }
            return _grid;
        }
    }

    public override void OnStart() => _ = Grid;

    public bool TryStep(Point direction) => Grid.TryMove(this, Cell + direction);

    public override void OnUpdate(GameTime gameTime)
    {
        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        ParentTransform.Position = Vector2.Lerp(ParentTransform.Position, Grid.CellToWorld(Cell), 1f - MathF.Exp(-Snappiness * dt));
    }

    // jumps straight into the target cell w/o easing
    public bool Teleport(Point cell)
    {
        if (!Grid.CanEnter(cell)) return false;
        
        _grid.Unregister(this);
        Cell = cell;
        _grid.Register(this);
        ParentTransform.Position = _grid.CellToWorld(cell);
        return true;
    }

    // immediately stop occupying the cell. for dev purposes since dead cell actors are calculated after turns and sometimes I need enemies destroyed NOW
    public void Leave()
    {
        _grid?.Unregister(this);
    }

    public override void OnDestroy()
    {
        _grid?.Unregister(this);
    }
}
