using System;
using FinalTermProject.Content.Scripts.Common;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoUI;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.Screens;

// shared pieces for the full-screen menus so start/end/pause all look the same
public static class ScreenUi
{
    // ui is laid out for 960x540 and scaled by whole numbers, same as the world camera, so ui pixels and world pixels are the same size
    public static readonly Vector2 Reference = new(960, 540);

    public static SpriteFont Font => FinalProject.Singleton.Assets.Load<SpriteFont>("Fonts/FusionPixelProportional");
    public static SpriteFont MonoFont => FinalProject.Singleton.Assets.Load<SpriteFont>("Fonts/FusionPixelMono");

    public static NeoCanvas Canvas(int order = 0) => new()
    {
        ScaleMode = NeoCanvasScaleMode.ScaleWithScreen,
        ReferenceResolution = Reference,
        PixelPerfect = true,
        Order = order
    };

    // a panel covering the whole canvas
    public static NeoPanel Backdrop(Color color) => new()
    {
        Color = color,
        ScreenTransform = { WidthMode = NeoUISizing.Fill, HeightMode = NeoUISizing.Fill }
    };

    // big centered text. scaled visually since the pixel font only has one size
    public static NeoLabel Title(string text, Color color, float anchorY, float scale = 4f) => new()
    {
        Text = text, Font = Font, Color = color,
        ScreenTransform = { Anchor = new Vector2(0.5f, anchorY), Pivot = new Vector2(0.5f), Scale = new Vector2(scale) }
    };

    public static NeoLabel Text(string text, Color color, float anchorY) => new()
    {
        Text = text, Font = Font, Color = color,
        ScreenTransform = { Anchor = new Vector2(0.5f, anchorY), Pivot = new Vector2(0.5f) }
    };

    // NeoButton is text only, so the box behind it is a panel. the button itself is sized to the whole box so the whole box is clickable
    public static NeoPanel Button(string text, Action onClick)
    {
        NeoPanel box = new() { Color = Palette.Surface0 };
        box.Children.Add(new NeoButton
        {
            Text = text, Font = Font,
            Color = Palette.Text, HoverColor = Palette.Lavender, PressedColor = Palette.Overlay1,
            OnClick = onClick,
            ScreenTransform = { Size = new Vector2(160, 26) }
        });
        return box;
    }

    public static NeoFlexBox Menu(float anchorY, params NeoPanel[] buttons)
    {
        NeoFlexBox menu = new()
        {
            Direction = NeoFlexDirection.Column, Gap = 8,
            ScreenTransform = { Anchor = new Vector2(0.5f, anchorY), Pivot = new Vector2(0.5f, 0f) }
        };
        foreach (NeoPanel button in buttons) menu.Children.Add(button);
        return menu;
    }
}
