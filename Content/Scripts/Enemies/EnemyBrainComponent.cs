using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;

namespace FinalTermProject.Content.Scripts.Enemies;

public abstract class EnemyBrainComponent : NeoComponent
{
    public EnemyComponent Enemy { get; init; }

    protected Point Cell => Enemy.Body.Cell;

    // returns true IF moved or attacked
    public abstract bool TakeTurn(PlayerComponent player);

    // AoE Preview
    public abstract IEnumerable<Point> DangerCells();

    // the damage it would do right now If turn ends rn
    public int PredictHit(PlayerComponent player)
    {
        foreach (Point cell in DangerCells())
        {
            if (cell == player.Body.Cell) 
                return Enemy.Stat.Damage;
        }
        return 0;
    }

    protected void Hit(PlayerComponent player)
    {
        int blocked = Math.Min(RunGameMan.Singleton.Block, Enemy.Stat.Damage);
        RunGameMan.Singleton.TakeHit(Enemy.Stat.Damage);
        player.Hurt(Enemy.Stat.Damage - blocked, blocked);
        ParentObject.GetComponent<SquashAnimComponent>()?.Punch(0.8f);
    }
}
