using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Levels;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableActions;
using NeoGameLib.NeoMapping.DurableActions.Context;
using NeoGameLib.NeoMapping.DurableMap;

namespace FinalTermProject.Content.Scripts.Grid;

// note to self: this comp describes the rules of the floor
// one per floor
public class GridComponent : NeoComponent
{
    public const string SolidTag = "solid";

    private readonly HashSet<Point> _blocked = new();
    private readonly Dictionary<Point, GridBodyComponent> _occupants = new();
    private readonly Dictionary<Point, List<CellEventComponent>> _events = new();

    public Point CellSize { get; private set; }
    public Vector2 Origin { get; private set; } // world position of cell (0, 0)'s center
    public Point Size { get; private set; } // columns x rows

    public void Build(NeoMap map, List<NeoObject> created)
    {
        CellSize = map.CellSize;
        Origin = map.Origin;

        int rows = 0, cols = 0;
        foreach (NeoMapLayer layer in map.Layers)
        {
            rows = Math.Max(rows, layer.Rows.Count);
            foreach (string row in layer.Rows) cols = Math.Max(cols, row.Length);
        }
        Size = new Point(cols, rows);

        foreach (NeoObject obj in created) Track(obj);
    }

    // reads an object's rules into the grid
    public void Track(NeoObject obj)
    {
        Point cell = WorldToCell(obj.Transform.Position);
        if (obj.Tags.Contains(SolidTag)) _blocked.Add(cell);

        if (obj.TryGetComponent(out CellEventComponent cellEvent))
        {
            if (!_events.TryGetValue(cell, out List<CellEventComponent> list)) _events[cell] = list = new();
            list.Add(cellEvent);
        }
    }

    // true if a live cell event (exit, recovery packet...) sits on this cell
    public bool HasCellEvent(Point cell) => _events.TryGetValue(cell, out List<CellEventComponent> list) && list.Exists(e => e.IsAttached);

    public Vector2 CellToWorld(Point cell) => Origin + new Vector2(cell.X * CellSize.X, cell.Y * CellSize.Y);

    public Point WorldToCell(Vector2 world) => new(
        (int) MathF.Round((world.X - Origin.X) / CellSize.X),
        (int) MathF.Round((world.Y - Origin.Y) / CellSize.Y)
    );

    public bool InBounds(Point cell) => cell.X >= 0 && 
                                        cell.Y >= 0 && 
                                        cell.X < Size.X && 
                                        cell.Y < Size.Y;
    
    public bool IsBlocked(Point cell) => !InBounds(cell) || _blocked.Contains(cell);
    public GridBodyComponent GetOccupant(Point cell) => _occupants.GetValueOrDefault(cell);
    public bool CanEnter(Point cell) => !IsBlocked(cell) && !_occupants.ContainsKey(cell);

    internal void Register(GridBodyComponent body)
    {
        if (_occupants.TryGetValue(body.Cell, out GridBodyComponent other) && 
            other != body)
        {
            throw new InvalidOperationException(
                $"'{body.ParentObject.Name}' and '{other.ParentObject.Name}' both start on cell {body.Cell}");
        }

        _occupants[body.Cell] = body;
    }

    internal void Unregister(GridBodyComponent body)
    {
        if (_occupants.TryGetValue(body.Cell, out GridBodyComponent current) && 
            current == body)
        {
            _occupants.Remove(body.Cell);
        }
    }

    public bool TryMove(GridBodyComponent body, Point to)
    {
        if (!CanEnter(to)) return false;

        _occupants.Remove(body.Cell);
        body.Cell = to;
        _occupants[to] = body;

        if (body.ParentObject.HasComponent<PlayerComponent>()) RunEvents(to, body.ParentObject);
        return true;
    }

    private static readonly Point[] Sides = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    // shortest walk from `from` to `goal` (breadth first, 4 directions), or null if it's longer than maxLength or there isn't one.
    // the path leaves out `from` and ends on `goal`; goal may be occupied (it's usually the player), every other cell must be free
    public List<Point> FindPath(Point from, Point goal, int maxLength)
    {
        if (from == goal) return new List<Point>();

        Dictionary<Point, Point> cameFrom = new() { [from] = from };
        Queue<(Point Cell, int Length)> open = new();
        open.Enqueue((from, 0));

        while (open.TryDequeue(out (Point Cell, int Length) next))
        {
            if (next.Length >= maxLength) continue;

            foreach (Point side in Sides)
            {
                Point cell = next.Cell + side;
                if (cameFrom.ContainsKey(cell)) continue;
                if (cell != goal && !CanEnter(cell)) continue;

                cameFrom[cell] = next.Cell;
                if (cell == goal) return Unwind(cameFrom, from, goal);
                open.Enqueue((cell, next.Length + 1));
            }
        }
        return null;
    }

    // walking distance to every cell reachable from `from` within maxSteps (free cells only, `from` itself is 0)
    public Dictionary<Point, int> ReachableCells(Point from, int maxSteps)
    {
        Dictionary<Point, int> distance = new() { [from] = 0 };
        Queue<Point> open = new();
        open.Enqueue(from);
        while (open.TryDequeue(out Point cell))
        {
            if (distance[cell] >= maxSteps) continue;
            foreach (Point side in Sides)
            {
                Point next = cell + side;
                if (distance.ContainsKey(next) || !CanEnter(next)) continue;
                distance[next] = distance[cell] + 1;
                open.Enqueue(next);
            }
        }
        return distance;
    }

    private static List<Point> Unwind(Dictionary<Point, Point> cameFrom, Point from, Point goal)
    {
        List<Point> path = new();
        for (Point cell = goal; cell != from; cell = cameFrom[cell]) path.Add(cell);
        path.Reverse();
        return path;
    }

    public bool HasLineOfSight(Point a, Point b)
    {
        if (a.X != b.X && a.Y != b.Y) return false;

        Point step = new(Math.Sign(b.X - a.X), Math.Sign(b.Y - a.Y));
        for (Point cell = a + step; cell != b; cell += step)
        {
            if (IsBlocked(cell))
                return false;
        }
        return true;
    }

    private void RunEvents(Point cell, NeoObject arriving)
    {
        if (!_events.TryGetValue(cell, out List<CellEventComponent> events)) return;

        foreach (CellEventComponent cellEvent in events.ToArray())
        {
            if (!cellEvent.IsAttached || !cellEvent.Enabled) continue;

            NeoActionContext ctx = new(cellEvent.ParentObject, arriving);
            foreach (INeoAction action in cellEvent.OnEnter)
            {
                action.Invoke(ctx);
                
                if (!IsAttached) 
                    return;
            }
        }
    }
}
