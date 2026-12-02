using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Cards;
using NeoGameLib.Common;

namespace FinalTermProject.Content.Scripts.GameManagers;

// current run's deck
public class DeckGameMan : NeoSingleton<DeckGameMan>
{
    public const int HandSize = 6;
    public const string StarterDeck = "starter";

    private Random _rng = new();
    private readonly List<CardDef> _deck = new(), 
        _draw = new(), 
        _hand = new(), 
        _discard = new();

    public Action OnChanged = () => { };

    public IReadOnlyList<CardDef> Deck => _deck;
    public IReadOnlyList<CardDef> DrawPile => _draw;
    public IReadOnlyList<CardDef> Hand => _hand;
    public IReadOnlyList<CardDef> DiscardPile => _discard;

    public int Reshuffles { get; private set; }

    public void SetSeed(int seed) => _rng = new Random(seed);

    public void ResetDeck()
    {
        _deck.Clear();
        _deck.AddRange(CardLibrary.Deck(StarterDeck));
        ClearPiles();
        OnChanged?.Invoke();
    }

    public void AddToDeck(CardDef card)
    {
        _deck.Add(card);
        OnChanged?.Invoke();
    }

    // shuffle & start fresh
    public void StartFloor()
    {
        ClearPiles();
        _draw.AddRange(_deck);
        Shuffle(_draw);
        DrawHand();
    }

    public void DrawHand()
    {
        while (_hand.Count < HandSize)
        {
            if (_draw.Count == 0)
            {
                if (_discard.Count == 0) 
                    break; // whole deck is already in hand
                Reshuffle();
            }

            _hand.Add(_draw[^1]);
            _draw.RemoveAt(_draw.Count - 1);
        }
        OnChanged?.Invoke();
    }

    public CardDef TakeFromHand(int index)
    {
        CardDef card = _hand[index];
        _hand.RemoveAt(index);
        return card;
    }

    public void Discard(CardDef card)
    {
        _discard.Add(card);
        OnChanged?.Invoke();
    }

    public void DiscardHand()
    {
        _discard.AddRange(_hand);
        _hand.Clear();
        OnChanged?.Invoke();
    }

    private void Reshuffle()
    {
        _draw.AddRange(_discard);
        _discard.Clear();
        Shuffle(_draw);
        Reshuffles++;
        RunGameMan.Singleton.PayForReshuffle();

    }

    private void ClearPiles()
    {
        _draw.Clear();
        _hand.Clear();
        _discard.Clear();
        Reshuffles = 0;
    }

    private void Shuffle(List<CardDef> cards)
    {
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = _rng.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }
}
