using System;
using Microsoft.Xna.Framework;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Common;

// same lerp camera as assignment 4, plus a zoom that follows the viewport size
public class CameraFollowComponent : NeoComponent
{
    // the world is designed for a 960x540 view (20x11 tiles of 48px). bigger viewports zoom by whole numbers so pixels stay square
    public const float ReferenceHeight = 540f;

    public Transform Target { get; set; }
    public float Snappiness { get; set; } = 8f;
    public NeoCamera Camera { get; private set; }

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
        if (Target is not null) ParentTransform.Position = Target.Position;
    }

    public override void OnUpdate(GameTime gameTime)
    {
        UpdateZoom(); // every frame because the window can be resized or go fullscreen at any time
        if (Target is null) return;

        float dt = (float) gameTime.ElapsedGameTime.TotalSeconds;
        ParentTransform.Position = Vector2.Lerp(ParentTransform.Position, Target.Position, 1f - MathF.Exp(-Snappiness * dt));
    }

    private void UpdateZoom()
    {
        Camera.Zoom = MathF.Max(1f, MathF.Floor(RenderBus.GraphicsViewport.Height / ReferenceHeight));
    }
}
