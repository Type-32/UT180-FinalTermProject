using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Cards;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoUI;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.UI;

// draw card from the blank template
public class CardElement : NeoUIElement
{
    public static readonly Vector2 Size = new(140, 200);

    private static readonly Point ArtAt = new(7, 49);
    private static readonly Point ArtSize = new(126, 55);
    private static readonly Rectangle CostSlot = new(10, 9, 20, 22);
    private static readonly Rectangle NameSlot = new(44, 9, 87, 22);
    private static readonly Rectangle TypeSlot = new(17, 111, 106, 11);
    private static readonly Rectangle DescriptionSlot = new(7, 122, 126, 70); // yes I hardcoded the positions
    private const float DescriptionPadding = 4f;
    private const float DescriptionScale = 1f;

    private readonly List<(string Text, Color Color, Vector2 At)> _words = new();
    private float _wordsScale = -1f;

    public CardDef Card { get; }
    public bool Selected { get; set; }
    public bool Dimmed { get; set; }

    // pos var for lerping
    public Vector2 Current { get; set; }
    public float DenyTime { get; set; }

    public CardElement(CardDef card)
    {
        Card = card;
        ScreenTransform.Anchor = new Vector2(1f, 1f); // positions are measured from the bottom right of the screen
        ScreenTransform.Pivot = Vector2.Zero;
        ScreenTransform.Size = Size;
        ScreenTransform.WidthMode = NeoUISizing.Fixed;
        ScreenTransform.HeightMode = NeoUISizing.Fixed;
    }

    protected override void OnDraw(SpriteBatch spriteBatch)
    {
        Vector2 at = ScreenTransform.LayoutPosition;
        Texture2D pixel = WhiteCell;
        SpriteFont font = ScreenUi.Font;
        float small = SmallTextScale();

        if (Card.ArtTexture is { } art) 
            spriteBatch.Draw(art, at + ArtAt.ToVector2(), Tint(Color.White));
        else 
            spriteBatch.Draw(pixel, new Rectangle((at + ArtAt.ToVector2()).ToPoint(), ArtSize), Tint(Palette.Surface0));

        spriteBatch.Draw(Template, at, Tint(Color.White));

        if (Selected)
            DrawOutline(spriteBatch, pixel, new Rectangle(at.ToPoint(), Size.ToPoint()), 2, Palette.Lavender);

        DrawCentered(spriteBatch, font, Card.Cost.ToString(), at, CostSlot, 1f, Color.White);

        // for long names a smaller font size is used instead of overflow/clipping
        float nameScale = font.MeasureString(Card.Name).X <= NameSlot.Width - 6 ? 1f : small;
        DrawCentered(spriteBatch, font, Card.Name, at, NameSlot, nameScale, Color.White);
        DrawCentered(spriteBatch, font, Card.Type.ToString().ToUpperInvariant(), at, TypeSlot, small, Palette.Text);

        if (_wordsScale != DescriptionScale) 
            LayoutDescription(font, DescriptionScale);
        
        Vector2 box = at + DescriptionSlot.Location.ToVector2();
        
        foreach ((string text, Color color, Vector2 offset) in _words) // this format gives me Unity ECS Query PTSD
        {
            spriteBatch.DrawString(font, text, Snap(box + offset), Tint(color), 0f, Vector2.Zero, DescriptionScale, SpriteEffects.None,
                0f);
        }
    }

    private float SmallTextScale()
    {
        float scale = Canvas?.Scale ?? 1f;
        return scale >= 2f ? MathF.Floor(scale / 2f) / scale : 1f;
    }

    private void LayoutDescription(SpriteFont font, float scale)
    {
        _words.Clear();
        _wordsScale = scale;

        float space = font.MeasureString(" ").X * scale;
        float lineHeight = font.LineSpacing * scale;
        float right = DescriptionSlot.Width - DescriptionPadding;
        float y = DescriptionPadding;

        foreach (List<CardTextSegment> line in Card.DescriptionLines)
        {
            const string bullet = "•";
            _words.Add((bullet, Color.White, new Vector2(DescriptionPadding, y)));
            float indent = DescriptionPadding + font.MeasureString(bullet).X * scale + space;
            float x = indent;
            bool lineStart = true, spaceBefore = false;

            foreach (CardTextSegment segment in line)
            {
                if (segment.Text.Length == 0) continue;
                Color color = segment.Color ?? Color.White;
                // "{blue|1 tile}." -> "1 tile."
                bool glue = !lineStart && !spaceBefore && !char.IsWhiteSpace(segment.Text[0]);
                spaceBefore = char.IsWhiteSpace(segment.Text[^1]);
                string[] words = segment.Text.Split(' ', StringSplitOptions.RemoveEmptyEntries);

                for (int i = 0; i < words.Length; i++)
                {
                    float width = font.MeasureString(words[i]).X * scale;
                    if (i == 0 && glue) x -= space;
                    else if (x > indent && x + width > right)
                    {
                        x = indent;
                        y += lineHeight;
                    }

                    _words.Add((words[i], color, new Vector2(x, y)));
                    x += width + space;
                    lineStart = false;
                }
            }
            y += lineHeight + 2f;
        }
    }

    private void DrawCentered(SpriteBatch spriteBatch, SpriteFont font, string text, Vector2 card, Rectangle slot, float scale, Color color)
    {
        Vector2 size = font.MeasureString(text) * scale;
        Vector2 at = card + slot.Location.ToVector2() + (slot.Size.ToVector2() - size) / 2f;
        spriteBatch.DrawString(font, text, Snap(at), Tint(color), 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }

    // the card grays out when it costs more energy than what you currently have
    private Color Tint(Color color) => Dimmed ? new Color(color.ToVector3() * 0.5f) : color;

    // rounds to whole screen pixels to avoid the text being smeared by the point sampler
    private Vector2 Snap(Vector2 ui)
    {
        float scale = Canvas?.Scale ?? 1f;
        return new Vector2(MathF.Round(ui.X * scale), MathF.Round(ui.Y * scale)) / scale;
    }

    private static void DrawOutline(SpriteBatch spriteBatch, Texture2D pixel, Rectangle box, int thickness, Color color)
    {
        box.Inflate(thickness, thickness);
        spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, box.Width, thickness), color);
        spriteBatch.Draw(pixel, new Rectangle(box.X, box.Bottom - thickness, box.Width, thickness), color);
        spriteBatch.Draw(pixel, new Rectangle(box.X, box.Y, thickness, box.Height), color);
        spriteBatch.Draw(pixel, new Rectangle(box.Right - thickness, box.Y, thickness, box.Height), color);
    }

    private static Texture2D Template => FinalProject.Singleton.Assets.Load<Texture2D>("Sprites/blank_card_slot_in");
    private static Texture2D WhiteCell => FinalProject.Singleton.Assets.Load<Texture2D>("Sprites/whitecell");
}
