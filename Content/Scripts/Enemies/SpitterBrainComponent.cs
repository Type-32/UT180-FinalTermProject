using FinalTermProject.Content.Scripts.GameManagers;
using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using NeoGameLib.NeoGrid;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;

namespace FinalTermProject.Content.Scripts.Enemies;

public class SpitterBrainComponent : EnemyBrainComponent
{
    public override bool TakeTurn(PlayerComponent player)
    {
        if (!CanSee(player.Body.Cell)) 
            return false;

        // the spit is just for display vfx, damage is immediate
        VfxComponent.Of(ParentWorld)?.Projectile(ParentTransform.Position + new Vector2(0, -4), player.ParentTransform.Position, Palette.Mauve);
        AudioGameMan.Singleton.Play("spit");
        Hit(player);
        return true;
    }

    public override IEnumerable<Point> DangerCells()
    {
        NeoGridComponent grid = Enemy.Body.Grid;
        foreach (Point side in NeoGridMath.Four)
        {
            foreach (Point cell in NeoGridMath.Line(Cell, side, Enemy.Stat.Range))
            {
                if (grid.IsBlocked(cell)) break;
                if (grid.GetOccupant(cell) is { } body && !body.ParentObject.HasComponent<PlayerComponent>()) break;
                
                yield return cell;
            }
        }
    }

    public bool CanSee(Point target)
    {
        if (!NeoGridMath.IsStraight(Cell, target)) return false;
        if (NeoGridMath.StepDistance(Cell, target) > Enemy.Stat.Range) return false;

        // walls and anyone standing in between both block the spit
        NeoGridComponent grid = Enemy.Body.Grid;
        return NeoGridSearch.LineOfSight(Cell, target, cell => !grid.IsBlocked(cell) && grid.GetOccupant(cell) is null);
    }
}
