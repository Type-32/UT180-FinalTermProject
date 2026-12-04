using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Grid;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using NeoGameLib.Common.StateMachine;

namespace FinalTermProject.Content.Scripts.Enemies;

// idle until player comes within Range
public class SlimeBrainComponent : EnemyBrainComponent
{
    public const int GiveUpRange = 8;

    private static readonly Point[] Sides = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };

    private static readonly GameTime OneTurn = new();

    private NeoStateMachine<SlimeBrainComponent> _machine;
    private NeoState<SlimeBrainComponent> _idle, _chase;
    private List<Point> _path; // route to player

    public string State => _machine.Current?.ToString();

    public override void OnAwake()
    {
        _machine = new NeoStateMachine<SlimeBrainComponent>(this);
        _idle = _machine.AddState("idle");
        _chase = _machine.AddState("chase");
        _machine.AddTransition(_idle, _chase, () => _path is not null && _path.Count <= Enemy.Stat.Range);
        _machine.AddTransition(_chase, _idle, () => _path is null || _path.Count > GiveUpRange);
        _machine.Start(_idle);
    }

    public override bool TakeTurn(PlayerComponent player)
    {
        Point target = player.Body.Cell;
        _path = Enemy.Body.Grid.FindPath(Cell, target, GiveUpRange + 1);
        _machine.Update(OneTurn);

        if (_machine.Current != _chase) 
            return false;
        if (Distance(Cell, target) == 1)
        {
            Hit(player);
            return true;
        }
        if (_path.Count <= 1 || !Enemy.Body.TryStep(_path[0] - Cell))
            return false;
        
        VfxComponent.Of(ParentWorld)?.Dust(ParentTransform.Position + new Vector2(0, 14));
        return true;
    }

    // anything next to it becomes collateral
    public override IEnumerable<Point> DangerCells()
    {
        GridComponent grid = Enemy.Body.Grid;
        foreach (Point side in Sides)
        {
            if (!grid.IsBlocked(Cell + side)) 
                yield return Cell + side;
        }
    }
}
