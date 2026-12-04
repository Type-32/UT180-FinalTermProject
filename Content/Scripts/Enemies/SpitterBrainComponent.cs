using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Grid;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Enemies;

// stationary. spits at you when you're in its row or column within Range
public class SpitterBrainComponent : EnemyBrainComponent
{
    public override bool TakeTurn(PlayerComponent player)
    {
        if (!CanSee(player.Body.Cell)) 
            return false;

        // the spit is just for display vfx, damage is immediate
        VfxComponent.Of(ParentWorld)?.Projectile(ParentTransform.Position + new Vector2(0, -4), player.ParentTransform.Position, Palette.Mauve);
        Hit(player);
        return true;
    }

    private static readonly Point[] Sides = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    // its four lanes, out to Range, each stopping at a wall or at anyone in the way
    public override IEnumerable<Point> DangerCells()
    {
        GridComponent grid = Enemy.Body.Grid;
        foreach (Point side in Sides)
        {
            for (int i = 1; i <= Enemy.Stat.Range; i++)
            {
                Point cell = Cell + new Point(side.X * i, side.Y * i);
                
                if (grid.IsBlocked(cell)) break;
                if (grid.GetOccupant(cell) is { } body && !body.ParentObject.HasComponent<PlayerComponent>()) break;
                
                yield return cell;
            }
        }
    }

    public bool CanSee(Point target)
    {
        if (target.X != Cell.X && target.Y != Cell.Y) return false;
        if (Distance(Cell, target) > Enemy.Stat.Range) return false;

        GridComponent grid = Enemy.Body.Grid;
        Point step = new(Math.Sign(target.X - Cell.X), Math.Sign(target.Y - Cell.Y));
        
        for (Point cell = Cell + step; cell != target; cell += step)
        {
            if (grid.IsBlocked(cell) || grid.GetOccupant(cell) is not null) 
                return false;
        }
        return true;
    }
}
