using System;
using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Combat;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Items;
using FinalTermProject.Content.Scripts.Levels;
using FinalTermProject.Content.Scripts.Player;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoUI;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.UI;

// arrows at the edge of the screen pointing at the exit (flag), the nearest energy packet (paw) and the floor's key until you hold one, while they're off screen
public class IndicatorComponent : NeoComponent
{
    private const float EdgeInset = 28f; // ui units from the screen edge to the icon's center

    private sealed class Marker
    {
        public NeoImage Arrow, Icon;
    }

    private NeoCanvas _canvas;
    private Marker _exit, _packet, _key;
    private float _time;

    public PlayerComponent Player { get; init; }

    public override void OnStart()
    {
        _canvas = ScreenUi.Canvas(order: 9); // under the hud and the hand
        _exit = AddMarker("small_flag", Palette.Green);
        _packet = AddMarker("small_paw", Palette.Blue);
        _key = AddMarker("Items/key", Palette.Peach);
        _key.Icon.Color = Color.White;
        _canvas.Subscribe();
    }

    public override void OnDestroy() => _canvas?.Unsubscribe();

    private Marker AddMarker(string icon, Color color)
    {
        Marker marker = new()
        {
            Arrow = Centered(new NeoImage { Texture = Sprite("chevron_up"), Color = color }, 2),
            Icon = Centered(new NeoImage { Texture = Sprite(icon), Color = color }, 2)
        };
        _canvas.Children.Add(marker.Arrow);
        _canvas.Children.Add(marker.Icon);
        return marker;
    }

    public override void OnUpdate(GameTime gameTime)
    {
        if (_canvas is null) return;
        _time += (float) gameTime.ElapsedGameTime.TotalSeconds;

        NeoObject exit = ParentWorld.FindObjectsByTag(ThreatOverlayComponent.ExitTag).FirstOrDefault();
        Place(_exit, exit?.Transform.Position);

        NeoObject packet = null;
        if (Player.IsAttached && ParentWorld.FindComponent<RecoverySpawnerComponent>() is { } spawner)
            packet = spawner.Packets().OrderBy(p => Vector2.DistanceSquared(p.Transform.Position, Player.ParentTransform.Position)).FirstOrDefault();
        
        Place(_packet, packet?.Transform.Position);

        PickupComponent key = RunGameMan.Singleton.Keys > 0 ? null : PickupComponent.All(ParentWorld).FirstOrDefault(p => p.Kind == PickupKind.Key);
        Place(_key, key?.ParentTransform.Position);
    }

    private void Place(Marker marker, Vector2? world)
    {
        Vector2 size = _canvas.ScreenTransform.LayoutSize;
        bool show = world is not null && size.X > 0 && size.Y > 0;
        Vector2 point = Vector2.Zero;
        if (show)
        {
            point = _canvas.ScreenToCanvas(RenderBus.WorldToScreen(world.Value));
            
            show = (point.X < 0 || 
                    point.Y < 0 || 
                    point.X > size.X || 
                    point.Y > size.Y); // only while it's off screen
        }

        marker.Arrow.Visible = marker.Icon.Visible = show;
        
        if (!show) 
            return;

        // walk from the screen center toward the target until we collide with the inset border
        Vector2 center = size / 2f;
        Vector2 toward = point - center;
        Vector2 half = center - new Vector2(EdgeInset);
        float t = MathF.Min(half.X / MathF.Max(MathF.Abs(toward.X), 0.001f), half.Y / MathF.Max(MathF.Abs(toward.Y), 0.001f));
        Vector2 at = center + toward * t;
        float bob = MathF.Sin(_time * 5f) * 2f;

        bool sideways = MathF.Abs(toward.X) * half.Y > MathF.Abs(toward.Y) * half.X;
        Vector2 dir = sideways ? new Vector2(MathF.Sign(toward.X), 0) : new Vector2(0, MathF.Sign(toward.Y));

        marker.Icon.ScreenTransform.Position = Round(at - dir * 6f);
        marker.Arrow.ScreenTransform.Position = Round(at + dir * (18f + bob));
        marker.Arrow.ScreenTransform.Rotation = MathF.Atan2(dir.Y, dir.X) + MathF.PI / 2f; // the chevron points up
    }

    private static Vector2 Round(Vector2 v) => new(MathF.Round(v.X), MathF.Round(v.Y));

    private static NeoImage Centered(NeoImage image, int scale)
    {
        image.ScreenTransform.Anchor = Vector2.Zero;
        image.ScreenTransform.Pivot = new Vector2(0.5f);
        image.ScreenTransform.Size = image.Texture!.Bounds.Size.ToVector2() * scale;
        return image;
    }

    private Texture2D Sprite(string name) => Assets.Load<Texture2D>($"Sprites/{name}");
}
