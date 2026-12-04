using System;
using System.Collections.Generic;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.Common;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoMapping.DurableSpecifications;
using NeoGameLib.NeoRendering.Particles;

namespace FinalTermProject.Content.Scripts.Effects;

// the floor's oneshot effects (sparks, dust, icons, floating numbers, spit)
public class VfxComponent : NeoComponent
{
    private const float Up = -MathF.PI / 2f;

    private readonly Dictionary<string, NeoParticleEmitter> _emitters = new();

    public static VfxComponent Of(NeoWorld world) => world?.FindComponent<VfxComponent>();

    public void Burst(Vector2 at, Color color, int count = 10, float speed = 120f, float size = 3f, float life = 0.45f, float gravity = 260f)
    {
        NeoParticleEmitter emitter = Emitter($"burst {color.PackedValue} {speed} {size} {life} {gravity}", () => new NeoParticleSettings
        {
            Speed = (speed * 0.4f, speed), StartSize = (MathF.Max(1f, size * 0.6f), size * 1.2f), Lifetime = (life * 0.7f, life),
            Gravity = new Vector2(0, gravity), Drag = 3f,
            ColorOverLifetime = FadeOut(color)
        });
        Fire(emitter, at, count);
    }

    public void Dust(Vector2 feet) => Burst(feet, Palette.Overlay1 * 0.8f, count: 5, speed: 40f, size: 2f, life: 0.3f, gravity: -20f);

    public void Icons(Vector2 at, string icon, Color color, int count = 3)
    {
        NeoParticleEmitter emitter = Emitter($"icons {icon} {color.PackedValue}", () => new NeoParticleSettings
        {
            Shape = NeoEmissionShape.Box(new Vector2(30, 12), Up, 0.6f),
            Speed = (45f, 70f), Drag = 1f, Lifetime = (0.8f, 1f),
            ColorOverLifetime = FadeOut(color)
        }, texture: Icon(icon));
        Fire(emitter, at, count);
    }

    public void Mark(Vector2 at, string icon, Color color, float scale = 2f, float life = 0.35f)
    {
        NeoParticleEmitter emitter = Emitter($"mark {icon} {color.PackedValue} {scale} {life}", () => new NeoParticleSettings
        {
            Speed = 0f, StartSize = scale, Lifetime = life,
            SizeOverLifetime = NeoCurve.Of(0.6f, 1.1f, 1f, 1f), // pops a little past full size, then settles
            ColorOverLifetime = FadeOut(color)
        }, texture: Icon(icon));
        Fire(emitter, at, 1);
    }

    public void Sparkle(Vector2 at, Color color)
    {
        NeoParticleEmitter emitter = Emitter($"sparkle {color.PackedValue}", () => new NeoParticleSettings
        {
            Shape = NeoEmissionShape.Box(new Vector2(34, 30), Up, 0f),
            Speed = 18f, StartSize = 2f, Lifetime = 0.6f,
            ColorOverLifetime = FadeOut(color)
        });
        Fire(emitter, at, 2);
    }

    public void Text(Vector2 at, string text, Color color)
    {
        Vector2 start = at + new Vector2(0, -26);
        TextEmitter("text shadow", Palette.Crust).ParentTransform.Position = start + Vector2.One;
        _emitters["text shadow"].EmitText(text);
        NeoParticleEmitter emitter = TextEmitter($"text {color.PackedValue}", color);
        emitter.ParentTransform.Position = start;
        emitter.EmitText(text);
    }

    public void Projectile(Vector2 from, Vector2 to, Color color, float duration = 0.16f, Action onArrive = null)
    {
        NeoParticleEmitter emitter = Emitter($"shot {color.PackedValue}", () => new NeoParticleSettings { StartSize = 8f });
        Vector2 path = to - from;
        
        emitter.Settings.Shape = NeoEmissionShape.Cone(MathF.Atan2(path.Y, path.X), 0f);
        emitter.Settings.Speed = path.Length() / duration;
        emitter.Settings.Lifetime = duration;
        Fire(emitter, from, 1);

        NeoTimer landing = new(duration);
        landing.OnFinished = () =>
        {
            if (!IsAttached) return; // the floor is destructed mid-flight somehow
            Burst(to, color, count: 8, speed: 90f, size: 3f, life: 0.35f);
            onArrive?.Invoke();
        };
        landing.Start();
    }

    public void Shake(float amount) => ParentWorld.FindComponent<CameraFollowComponent>()?.Shake(amount);

    private NeoParticleEmitter TextEmitter(string key, Color color) => Emitter(key, () => new NeoParticleSettings
    {
        Shape = NeoEmissionShape.Cone(Up, 0f),
        Speed = 34f, Drag = 2f, Lifetime = 0.9f,
        ColorOverLifetime = FadeOut(color)
    }, font: ScreenUi.MonoFont);

    // full colour for the first half, then fades to nothing
    private Texture2D Icon(string name) => Assets.Load<Texture2D>($"Sprites/{name}");

    private static NeoGradient FadeOut(Color color) =>
        NeoGradient.Of(color, color, new NeoColor(color.R, color.G, color.B, 0));

    private NeoParticleEmitter Emitter(string key, Func<NeoParticleSettings> settings, Texture2D texture = null, SpriteFont font = null)
    {
        if (_emitters.TryGetValue(key, out NeoParticleEmitter emitter) && emitter.IsAttached) return emitter;

        NeoParticleSettings s = settings();
        s.Rate = 0f; // nothing on its own, only when fired
        s.Loop = false;
        s.PlayOnAwake = false;

        NeoObject host = ParentWorld.Instantiate($"Vfx {key}", new Transform());
        emitter = host.AddComponent(new NeoParticleEmitter(RenderBus, texture, s) { Depth = Depths.Effect, Font = font });
        _emitters[key] = emitter;
        return emitter;
    }

    private static void Fire(NeoParticleEmitter emitter, Vector2 at, int count)
    {
        emitter.ParentTransform.Position = at;
        emitter.Emit(count);
    }
}
