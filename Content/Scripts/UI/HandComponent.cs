using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Cards;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoInput;
using NeoGameLib.NeoUI;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.UI;

public class HandComponent : NeoComponent
{
    private static readonly Vector2 RightmostCard = new(-136, -110); // top left of the rightmost card
    private static readonly Vector2 FanStep = new(-46, 14); // each card further left sits this much left and lower
    private const float LiftedY = -204f; // reveal whole card when hovered
    private const float SelectedLift = 24f;
    private const float Snappiness = 14f;

    private readonly List<CardElement> _cards = new();
    private readonly List<CardElement> _drawOrder = new();
    private NeoCanvas _canvas;
    private NeoUIElement _cardLayer;
    private NeoLabel _piles, _hint;
    private NeoPanel _endTurn;

    public TurnManagerComponent Turn { get; init; }
    public int? Hovered { get; private set; }

    private static DeckGameMan Deck => DeckGameMan.Singleton;

    public override void OnStart()
    {
        _canvas = ScreenUi.Canvas(order: 10);

        // plain element filling the screen
        _cardLayer = new NeoUIElement { ScreenTransform = { WidthMode = NeoUISizing.Fill, HeightMode = NeoUISizing.Fill } };
        _canvas.Children.Add(_cardLayer);

        _endTurn = ScreenUi.Button("End Turn", () => Turn.EndTurn());
        _endTurn.ScreenTransform.Anchor = new Vector2(1f, 1f);
        _endTurn.ScreenTransform.Pivot = new Vector2(1f, 1f);
        _endTurn.ScreenTransform.Position = new Vector2(-12, -212);
        _canvas.Children.Add(_endTurn);

        _piles = new NeoLabel
        {
            Font = ScreenUi.MonoFont, Color = Palette.Subtext0,
            ScreenTransform = { Anchor = new Vector2(1f, 1f), Pivot = new Vector2(1f, 1f), Position = new Vector2(-12, -244) }
        };
        _canvas.Children.Add(_piles);

        _hint = new NeoLabel
        {
            Font = ScreenUi.Font, Color = Palette.Overlay2,
            ScreenTransform = { Anchor = new Vector2(0.5f, 1f), Pivot = new Vector2(0.5f, 1f), Position = new Vector2(-100, -10) } // left of center, clear of the fanned cards
        };
        _canvas.Children.Add(_hint);

        _canvas.Subscribe();
        Deck.OnChanged += SyncCards;
        SyncCards();
    }

    public override void OnDestroy()
    {
        _canvas?.Unsubscribe();
        if (Deck is not null) Deck.OnChanged -= SyncCards;
    }

    // hand index of frontmost card under a window-pixel point
    public int? CardAt(Vector2 screen)
    {
        for (int i = _drawOrder.Count - 1; i >= 0; i--)
        {
            if (!_drawOrder[i].ContainsScreenPoint(screen)) 
                continue;

            int index = _cards.IndexOf(_drawOrder[i]);
            if (index >= 0) 
                return index;
        }
        return null;
    }

    public bool IsOverUi(Vector2 screen) => CardAt(screen) is not null || (_endTurn?.ContainsScreenPoint(screen) ?? false);

    // cute little shake when a card can't be played i.e. stepping into a wall
    public void Deny(int index)
    {
        if (index >= 0 && index < _cards.Count) 
            _cards[index].DenyTime = 0.25f;
    }

    private void SyncCards()
    {
        List<CardElement> old = new(_cards);
        _cards.Clear();

        for (int i = 0; i < Deck.Hand.Count; i++)
        {
            CardDef card = Deck.Hand[i];
            int match = old.FindIndex(e => e.Card == card);
            if (match >= 0)
            {
                _cards.Add(old[match]);
                old.RemoveAt(match);
            }
            else
            {
                _cards.Add(new CardElement(card)
                {
                    Current = new Vector2(RestingSpot(i, Deck.Hand.Count).X, 24)
                });
            }
        }
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (_canvas is null) return;
        
        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        Hovered = DevScript.Hover ?? (DevScript.Active ? null : CardAt(Input.MousePosition));
        int? focus = Hovered ?? Turn.Selected;

        for (int i = 0; i < _cards.Count; i++)
        {
            CardElement card = _cards[i];
            card.Selected = Turn.Selected == i;
            card.Dimmed = !RunGameMan.Singleton.CanAfford(card.Card.Cost);

            Vector2 target = TargetSpot(i, focus);
            card.Current = Vector2.Lerp(card.Current, target, 1f - MathF.Exp(-Snappiness * dt));

            Vector2 drawn = card.Current;
            if (card.DenyTime > 0f)
            {
                card.DenyTime -= dt;
                drawn.X += MathF.Sin(card.DenyTime * 60f) * 3f;
            }
            card.ScreenTransform.Position = new Vector2(MathF.Round(drawn.X), MathF.Round(drawn.Y));
        }

        Restack(focus);
        _piles.Text = $"Draw {Deck.DrawPile.Count}  Discard {Deck.DiscardPile.Count}";
        _hint.Text = Hint();
    }

    private static Vector2 RestingSpot(int index, int count) => RightmostCard + FanStep * (count - 1 - index);

    private Vector2 TargetSpot(int index, int? focus)
    {
        Vector2 spot = RestingSpot(index, _cards.Count);
        if (focus is not int f)
        {
            if (Turn.Selected == index) spot.Y -= SelectedLift;
            return spot;
        }

        if (index == f) return new Vector2(spot.X - 16, LiftedY);
        if (index < f) return spot + new Vector2(-64, 16); // the cards in front slide out
        spot.X += 16;
        if (Turn.Selected == index) spot.Y -= SelectedLift;
        return spot;
    }

    private void Restack(int? focus)
    {
        _drawOrder.Clear();
        for (int i = _cards.Count - 1; i >= 0; i--)
            if (i != focus) _drawOrder.Add(_cards[i]);
        if (focus is { } f && f >= 0 && f < _cards.Count) _drawOrder.Add(_cards[f]);

        bool same = _cardLayer.Children.Count == _drawOrder.Count;
        for (int i = 0; same && i < _drawOrder.Count; i++) same = _cardLayer.Children[i] == _drawOrder[i];
        if (same) return;

        _cardLayer.Children.Clear();
        foreach (CardElement card in _drawOrder) _cardLayer.Children.Add(card);
    }

    private string Hint() => Turn.EnemiesActing ? "Enemies are moving..." : Turn.SelectedCard switch
    {
        null => "1-6 or click: pick a card    E: end turn",
        { Aim: CardAim.Direction } => "WASD or click a tile: aim    Q: put back",
        _ => "Enter or pick it again: play    Q: put back"
    };
}
