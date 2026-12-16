using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Cards.Effects;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Enemies;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Items;
using FinalTermProject.Content.Scripts.Player;
using FinalTermProject.Content.Scripts.UI;
using Microsoft.Xna.Framework;
using NeoGameLib.Common;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoGrid;
using NeoGameLib.NeoInput;

namespace FinalTermProject.Content.Scripts.Cards;

// 1. pick card (1-6 key or click)
// 2. aim if card requires dir (WASD/arrows or click tile)
// 3. Q/right-click to put it back
public class TurnManagerComponent : NeoComponent
{
    private const float EnemyGap = 0.25f; // pause after each enemy that does something to allow players to follow what had happened

    private readonly PlayerComponent _player;
    private readonly NeoGridComponent _grid;
    private readonly Queue<EnemyComponent> _enemiesToAct = new();
    private NeoTimer _enemyTimer;

    public HandComponent Hand { get; private set; }
    public int? Selected { get; private set; }
    public bool EnemiesActing { get; private set; } // cutscene equivalent

    public CardDef SelectedCard => (Selected is { } i) ? Deck.Hand[i] : null;
    private static DeckGameMan Deck => DeckGameMan.Singleton;

    public TurnManagerComponent(PlayerComponent player, NeoGridComponent grid) : base()
    {
        _player = player;
        _grid = grid;
    }

    public override void OnAwake()
    {
        Hand = ParentObject.AddComponent(new HandComponent { Turn = this });
        _enemyTimer = new NeoTimer(EnemyGap) { OnFinished = NextEnemy };
    }

    public override void OnDestroy()
    {
        _enemyTimer?.Stop();
    }

    public override void OnStart()
    {
        RunGameMan.Singleton.ClearBlock();
        Deck.StartFloor();
    }

    public override void OnUpdate(GameTime gameTime)
    {
        // the enemy turn waits while the pause menu is up
        if (FinalProject.Singleton.Paused) _enemyTimer.Pause();
        else _enemyTimer.Resume();

        if (FinalProject.Singleton.Paused || !_player.IsAttached || EnemiesActing) return;
        if (Selected >= Deck.Hand.Count) 
            Selected = null;

        ReadKeys();
        if (!DevScript.Active) ReadMouse();
    }

    private void ReadKeys()
    {
        for (int i = 0; i < Controls.CardSlots.Length; i++)
        {
            if (Controls.Pressed(Controls.CardSlots[i]))
            {
                Select(i);
                return;
            }
        }

        if (Controls.Pressed(Controls.EndTurn)) EndTurn();
        else if (Controls.Pressed(Controls.Cancel)) Selected = null;
        else if (SelectedCard is { Aim: CardAim.None } && Controls.Pressed(Controls.Confirm)) TryPlay(Selected.Value, Point.Zero);
        else if (SelectedCard is { Aim: CardAim.Direction } && ReadDir() is var dir && dir != Point.Zero) TryPlay(Selected.Value, dir);
    }

    private static Point ReadDir()
    {
        if (Controls.Pressed(Controls.Up)) return new Point(0, -1);
        if (Controls.Pressed(Controls.Down)) return new Point(0, 1);
        if (Controls.Pressed(Controls.Left)) return new Point(-1, 0);
        if (Controls.Pressed(Controls.Right)) return new Point(1, 0);
        return Point.Zero;
    }

    private void ReadMouse()
    {
        if (!Input.LeftMouseButton.IsPressed()) return;

        Vector2 mouse = Input.MousePosition;
        if (Hand.CardAt(mouse) is int index)
        {
            Select(index);
            return;
        }
        if (Hand.IsOverUi(mouse)) return; // the end turn button handles its own click

        // clicking the floor aims a selected card towards that spot
        if (SelectedCard is { Aim: CardAim.Direction })
        {
            Point dir = DirectionTowards(RenderBus.ScreenToWorld(mouse));
            if (dir != Point.Zero) TryPlay(Selected.Value, dir);
        }
    }

    // up/down/left/right
    private Point DirectionTowards(Vector2 world)
    {
        return NeoGridMath.StepTowards(_player.Body.Cell, _grid.WorldToCell(world));
    }

    // picking the selected card again plays it IF it doesn't need aiming or puts it back IF it does need aiming
    public void Select(int index)
    {
        if (EnemiesActing || index < 0 || index >= Deck.Hand.Count) return;

        if (!RunGameMan.Singleton.CanAfford(Deck.Hand[index].Cost))
        {
            Hand.Deny(index);
            AudioGameMan.Singleton.Play("refuse", pitchJitter: 0f);
            return;
        }

        if (Selected == index)
        {
            if (SelectedCard.Aim == CardAim.None) 
                TryPlay(index, Point.Zero);
            else 
                Selected = null;
            
            return;
        }
        Selected = index;
    }

    public bool TryPlay(int index, Point direction)
    {
        if (EnemiesActing || FinalProject.Singleton.Paused || index < 0 || index >= Deck.Hand.Count) return false;

        CardDef card = Deck.Hand[index];
        if (card.Aim == CardAim.Direction && direction == Point.Zero) return false;

        CardContext ctx = new(_player, _grid, direction);
        if (direction.X != 0) _player.Face(direction.X);

        if (!RunGameMan.Singleton.CanAfford(card.Cost) || !card.Effects.TrueForAll(e => e.CanPlay(ctx)))
        {
            Hand.Deny(index);
            AudioGameMan.Singleton.Play("refuse", pitchJitter: 0f);
            
            if (direction != Point.Zero) 
                LockedDoorComponent.At(_grid, _player.Body.Cell + direction)?.Rattle();
            return false;
        }

        Selected = null;
        AudioGameMan.Singleton.Play("card_play", 0.7f);
        RunGameMan.Singleton.SpendEnergy(card.Cost);
        Deck.TakeFromHand(index);
        foreach (ICardEffect effect in card.Effects)
        {
            if (!ctx.OnFloor) break;
            effect.Apply(ctx);
        }
        Deck.Discard(card);

        CheckDeath();
        return true;
    }

    private static void CheckDeath()
    {
        if (RunGameMan.Singleton.IsDead) FinalProject.Singleton.EndRun(false);
    }

    // hand goes to discard, every enemy take turn one after another, then draw new hand
    public void EndTurn()
    {
        if (EnemiesActing || FinalProject.Singleton.Paused) return;

        Selected = null;
        AudioGameMan.Singleton.Play("end_turn", pitchJitter: 0f);
        Deck.DiscardHand();

        _enemiesToAct.Clear();
        foreach (EnemyComponent enemy in ParentWorld.FindComponents<EnemyComponent>()) _enemiesToAct.Enqueue(enemy);
        EnemiesActing = true;
        NextEnemy();
    }

    // idle enemies dont pause
    private void NextEnemy()
    {
        while (_enemiesToAct.TryDequeue(out EnemyComponent enemy))
        {
            if (!enemy.TakeTurn(_player)) continue;

            if (RunGameMan.Singleton.IsDead)
            {
                EnemiesActing = false;
                CheckDeath();
                return;
            }
            
            _enemyTimer.Start();
            return;
        }

        EnemiesActing = false;
        StartPlayerTurn();
        CheckDeath(); // to future me: check death every end turn since reshuffling costs HP
    }

    private void StartPlayerTurn()
    {
        RunGameMan.Singleton.ClearBlock();
        int before = RunGameMan.Singleton.Energy;
        RunGameMan.Singleton.RecoverEnergy(RunGameMan.EnergyPerTurn); // before drawing, so a reshuffle can spend it instead of HP
        
        if (RunGameMan.Singleton.Energy > before)
            VfxComponent.Of(ParentWorld)?.Text(_player.ParentTransform.Position, $"+{RunGameMan.Singleton.Energy - before} energy", Palette.Blue);
        Deck.DrawHand();
    }
}
