using System;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Effects;

// basically five NeoTextRenderers on one object, where four of them are dark copies
public class OutlinedTextComponent : NeoComponent
{
    private static readonly Vector2[] OutlineOffsets = { new(-1, 0), new(1, 0), new(0, -1), new(0, 1) };

    private readonly NeoTextRenderer[] _outline = new NeoTextRenderer[4];
    private NeoTextRenderer _text;
    private string _shown;
    private Vector2 _shownAlign = new(-1);

    public string Text { get; set; } = "";
    public Color Color { get; set; } = Color.White;
    public bool Visible { get; set; } = true;

    public Vector2 Align { get; set; } = new(0.5f);

    public override void OnAwake()
    {
        SpriteFont font = ScreenUi.MonoFont;
        
        for (int i = 0; i < _outline.Length; i++)
        {
            _outline[i] = ParentObject.AddComponent(new NeoTextRenderer(RenderBus, font)
                { Color = Palette.Crust, Depth = Depths.Effect });
        }
        
        _text = ParentObject.AddComponent(new NeoTextRenderer(RenderBus, font) { Depth = Depths.Effect });
    }

    public override void OnUpdate(GameTime gameTime)
    {
        _text.Color = Color;
        foreach (NeoTextRenderer copy in _outline)
        {
            copy.Enabled = Visible;
        }
        
        _text.Enabled = Visible;
        if (_shown == Text && _shownAlign == Align) 
            return;

        _shown = Text;
        _shownAlign = Align;
        Vector2 size = _text.Font.MeasureString(Text);
        
        if (size.X <= 0 || size.Y <= 0) 
            size = Vector2.One;

        Vector2 origin = new(MathF.Round(size.X * Align.X), MathF.Round(size.Y * Align.Y));
        _text.Text = Text;
        _text.Anchor = origin / size;
        
        for (int i = 0; i < _outline.Length; i++)
        {
            _outline[i].Text = Text;
            _outline[i].Anchor = (origin - OutlineOffsets[i]) / size;
        }
    }
}
