using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace FinalTermProject.Content.Scripts.Cards.Effects;

// reads { "type": "DamageEffect", "properties": { "amount": 10 } } into a DamageEffect.
internal sealed class CardEffectConverter : JsonConverter<ICardEffect>
{
    private static readonly Dictionary<string, Type> _types = typeof(ICardEffect).Assembly
        .GetTypes()
        .Where(t => t.IsPublic && !t.IsAbstract && !t.IsInterface && typeof(ICardEffect).IsAssignableFrom(t))
        .ToDictionary(t => t.Name);

    public override ICardEffect Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        JsonObject entry = JsonSerializer.Deserialize<JsonObject>(ref reader, options)
            ?? throw new JsonException("null effect entry");

        foreach (string key in entry.Select(p => p.Key))
        {
            if (key is not ("type" or "properties"))
                throw new JsonException($"invalid effect entry with '{key}'");
        }

        string name = (string) entry["type"] ?? throw new JsonException("an effect entry is missing its 'type'");
        if (!_types.TryGetValue(name, out Type type))
            throw new JsonException($"unknown effect '{name}' (known: {string.Join(", ", _types.Keys)})");

        JsonNode properties = entry["properties"] ?? new JsonObject();
        try
        {
            return (ICardEffect) properties.Deserialize(type, options);
        }
        catch (JsonException ex)
        {
            // the inner read starts its own path at $, rethrowing lets the outer one say which card this was
            throw new JsonException($"{name}: {ex.Message}", ex);
        }
    }

    public override void Write(Utf8JsonWriter writer, ICardEffect value, JsonSerializerOptions options) =>
        throw new NotSupportedException("readonly cards");
}
