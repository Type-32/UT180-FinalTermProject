using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using FinalTermProject.Content.Scripts.Cards.Effects;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.Common;
using NeoGameLib.NeoMapping;

namespace FinalTermProject.Content.Scripts.Cards;

// helper clas to load every card and deck list from Data/Cards/cards.json at startup
public static class CardLibrary
{
    public const string FilePath = "Data/Cards/cards.json";

    private static readonly Dictionary<string, CardDef> _cards = new();
    private static readonly Dictionary<string, Dictionary<string, int>> _decks = new();

    public static IReadOnlyDictionary<string, CardDef> All => _cards;

    public static CardDef Get(string id) =>
        _cards.TryGetValue(id, out CardDef card) ? card : throw new KeyNotFoundException($"no card with id '{id}' in {FilePath}");

    // deck list entries
    public static List<CardDef> Deck(string name)
    {
        if (!_decks.TryGetValue(name, out Dictionary<string, int> counts))
            throw new KeyNotFoundException($"no deck named '{name}' in {FilePath}");

        List<CardDef> deck = new();
        foreach ((string id, int count) in counts)
            for (int i = 0; i < count; i++) deck.Add(_cards[id]);
        return deck;
    }

    // same rules as the map files (copied from neogamelib source lol)
    private static JsonSerializerOptions Options()
    {
        JsonSerializerOptions options = new(NeoRegistry.Options);
        options.Converters.Add(new CardEffectConverter());
        return options;
    }

    public static void Load(AssetManager assets)
    {
        CardFile file;
        try
        {
            using Stream stream = TitleContainer.OpenStream(FilePath);
            file = JsonSerializer.Deserialize<CardFile>(new StreamReader(stream).ReadToEnd(), Options());
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException($"{FilePath} at {ex.Path ?? "?"}: {ex.Message}", ex);
        }

        _cards.Clear();
        _decks.Clear();

        foreach ((string id, CardDef card) in file.Cards)
        {
            try
            {
                card.Id = id;
                card.DescriptionLines = CardText.Parse(card.Description);
                if (card.Effects.Count == 0) 
                    throw new InvalidDataException("no effect");
                if (card.Aim == CardAim.None && card.Effects.Exists(e => e.NeedsDirection))
                    throw new InvalidDataException("effect requires dir input but provided 'none'");
                if (!string.IsNullOrEmpty(card.Art)) 
                    card.ArtTexture = assets.Load<Texture2D>(card.Art);
            }
            catch (Exception ex)
            {
                throw new InvalidDataException($"{FilePath}: invalid card '{id}': {ex.Message}", ex);
            }
            _cards[id] = card;
        }

        foreach ((string name, Dictionary<string, int> counts) in file.Decks)
        {
            foreach ((string id, int count) in counts)
            {
                if (!_cards.ContainsKey(id)) 
                    throw new InvalidDataException($"{FilePath}: deck '{name}' lists invalid '{id}'");
                if (count < 1) 
                    throw new InvalidDataException($"{FilePath}: deck '{name}' has {count} of invalid '{id}'");
            }
            _decks[name] = counts;
        }
    }

    internal sealed class CardFile
    {
        [JsonRequired] public Dictionary<string, CardDef> Cards { get; set; }
        public Dictionary<string, Dictionary<string, int>> Decks { get; set; } = new();
    }
}
