using System;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.UI;

public class HudComponent : NeoComponent
{
    private const int SpriteScale = 2;
    private static readonly Point PawPad = new(18, 21);
    private static readonly Vector2 PawAt = new(10, -10);
    private static readonly Vector2 BarAt = new(92, -10);

    private NeoCanvas _canvas;
    private NeoLabel _energy, _hp, _block, _incoming, _floor;
    private NeoImage _barFill;
    private NeoPanel _barDanger;
    private Vector2 _hpLine;
    private float _time;
    private Texture2D _fillTexture;

    public override void OnStart()
    {
        _canvas = ScreenUi.Canvas(order: 10);

        Texture2D paw = Assets.Load<Texture2D>("Sprites/Hud/manapaw");
        _canvas.Children.Add(BottomLeft(new NeoImage { Texture = paw }, PawAt, paw.Bounds.Size));

        _energy = new NeoLabel
        {
            Font = ScreenUi.Font,
            ScreenTransform =
            {
                Anchor = new Vector2(0f, 1f), Pivot = new Vector2(0.5f),
                Position = PawAt + new Vector2(PawPad.X, PawPad.Y - paw.Height) * SpriteScale,
                Scale = new Vector2(SpriteScale)
            }
        };
        _canvas.Children.Add(_energy);

        Texture2D barBg = Assets.Load<Texture2D>("Sprites/Hud/hp_bar_bg");
        _fillTexture = Assets.Load<Texture2D>("Sprites/Hud/hp_bar_fill");
        _canvas.Children.Add(BottomLeft(new NeoImage { Texture = barBg }, BarAt, barBg.Bounds.Size));
        _barFill = BottomLeft(new NeoImage { Texture = _fillTexture }, BarAt, _fillTexture.Bounds.Size);
        _canvas.Children.Add(_barFill);
        _barDanger = BottomLeft(new NeoPanel(), BarAt, Point.Zero);
        _canvas.Children.Add(_barDanger);

        Vector2 hpLine = BarAt + new Vector2(0, -barBg.Height * SpriteScale - 2);
        _hp = BottomLeft(new NeoLabel { Font = ScreenUi.MonoFont, Color = Palette.Green }, hpLine, Point.Zero);
        _canvas.Children.Add(_hp);

        _block = BottomLeft(new NeoLabel { Font = ScreenUi.MonoFont, Color = Palette.Sapphire }, hpLine + new Vector2(72, 0), Point.Zero);
        _canvas.Children.Add(_block);

        _hpLine = hpLine;
        _incoming = BottomLeft(new NeoLabel { Font = ScreenUi.MonoFont, Color = Palette.Red }, hpLine, Point.Zero);
        _canvas.Children.Add(_incoming);

        _floor = new NeoLabel
        {
            Font = ScreenUi.MonoFont, Color = Palette.Subtext0,
            ScreenTransform = { Anchor = new Vector2(1f, 0f), Pivot = new Vector2(1f, 0f), Position = new Vector2(-12, 10) }
        };
        _canvas.Children.Add(_floor);

        _canvas.Subscribe();
        Refresh();
    }

    public override void OnDestroy() => _canvas?.Unsubscribe();

    public override void OnUpdate(GameTime gameTime)
    {
        _time += (float) gameTime.ElapsedGameTime.TotalSeconds;
        Refresh();
    }

    private void Refresh()
    {
        if (_canvas is null) return;
        RunGameMan run = RunGameMan.Singleton;

        _energy.Text = run.Energy.ToString();
        _energy.Color = run.Energy == 0 ? Palette.Red : Color.White;

        _hp.Text = $"HP {run.Hp}/{run.MaxHp}";

        int width = run.MaxHp > 0 ? _fillTexture.Width * run.Hp / run.MaxHp : 0;
        _barFill.SourceRectangle = new Rectangle(0, 0, width, _fillTexture.Height);
        _barFill.ScreenTransform.Size = new Vector2(width, _fillTexture.Height) * SpriteScale;
        _barFill.Visible = width > 0;

        _block.Text = $"+{run.Block} block";
        _block.Visible = run.Block > 0;

        // calculate cost of ending turn
        int incoming = ParentWorld?.FindComponent<ThreatOverlayComponent>()?.Incoming ?? 0;
        int net = Math.Max(0, incoming - run.Block);
        _incoming.Visible = incoming > 0;
        _incoming.Text = net > 0 ? $"-{net} next turn" : "all blocked";
        _incoming.Color = net > 0 ? Palette.Red : Palette.Sapphire;
        float after = 72 + (_block.Visible ? ScreenUi.MonoFont.MeasureString(_block.Text).X + 8 : 0);
        _incoming.ScreenTransform.Position = _hpLine + new Vector2(after, 0);

        int lose = run.MaxHp > 0 ? _fillTexture.Width * Math.Min(net, run.Hp) / run.MaxHp : 0;
        _barDanger.Visible = lose > 0;
        _barDanger.Color = Palette.Red * (0.55f + 0.35f * MathF.Sin(_time * 6f));
        _barDanger.ScreenTransform.Position = BarAt + new Vector2((width - lose) * SpriteScale, 0);
        _barDanger.ScreenTransform.Size = new Vector2(lose, _fillTexture.Height) * SpriteScale;

        _floor.Text = $"Floor {run.Floor}/{FinalProject.Floors.Length}";
    }

    private static T BottomLeft<T>(T element, Vector2 offset, Point spriteSize) where T : NeoUIElement
    {
        element.ScreenTransform.Anchor = new Vector2(0f, 1f);
        element.ScreenTransform.Pivot = new Vector2(0f, 1f);
        element.ScreenTransform.Position = offset;
        if (spriteSize != Point.Zero) element.ScreenTransform.Size = spriteSize.ToVector2() * SpriteScale;
        return element;
    }
}
