using System.Collections.Generic;
using System.Text.Json.Serialization;
using FinalTermProject.Content.Scripts.Cards.Effects;
using Microsoft.Xna.Framework.Graphics;

namespace FinalTermProject.Content.Scripts.Cards;

// one card as written in Data/Cards/cards.json
public sealed class CardDef
{
    [JsonRequired] public string Name { get; init; }
    [JsonRequired] public CardType Type { get; init; }
    [JsonRequired] public int Cost { get; init; }
    [JsonRequired] public List<ICardEffect> Effects { get; init; }

    public string Art { get; init; } // content path
    public CardAim Aim { get; init; } = CardAim.None;
    public string Description { get; init; } = "";

    // not stored in json. this is filled in automatically on CardLibrary.Load
    [JsonIgnore] public string Id { get; internal set; }
    [JsonIgnore] public Texture2D ArtTexture { get; internal set; }
    [JsonIgnore] public List<List<CardTextSegment>> DescriptionLines { get; internal set; }

    public override string ToString() => Id;
}
