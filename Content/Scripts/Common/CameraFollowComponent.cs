using System;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Common;

public class CameraFollowComponent : NeoComponent
{
    // the world is a 960x540 view (20x11 tiles of 48px).
    public const float ReferenceHeight = 540f;

    public Transform Target { get; set; }
    public float Snappiness { get; set; } = 8f;
    public NeoCamera Camera { get; private set; }

    private Vector2 _followed;
    private float _shake;
    private readonly Random _rng = new();

    public override void OnAwake()
    {
        Camera = ParentObject.AddComponent(new NeoCamera(RenderBus));
        UpdateZoom();
    }

    public override void OnStart()
    {
        Snap();
    }

    public void Snap()
    {
        if (Target is not null) ParentTransform.Position = _followed = Target.Position;
    }

    // a quick jolt in pixels
    public void Shake(float amount) => _shake = MathF.Max(_shake, amount);

    public override void OnUpdate(GameTime gameTime)
    {
        UpdateZoom(); // every frame because the window can be resized or go fullscreen at any time
        if (Target is null) return;

        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        _followed = Vector2.Lerp(_followed, Target.Position, 1f - MathF.Exp(-Snappiness * dt));

        _shake = MathF.Max(0f, _shake - 40f * dt);
        Vector2 jolt = _shake > 0f ? new Vector2(_rng.NextSingle() * 2f - 1f, _rng.NextSingle() * 2f - 1f) * _shake : Vector2.Zero;
        ParentTransform.Position = _followed + jolt;
    }

    private void UpdateZoom()
    {
        Camera.Zoom = Math.Clamp(MathF.Floor(RenderBus.GraphicsViewport.Height / ReferenceHeight), 1f, Depths.MaxZoom);
    }
}
