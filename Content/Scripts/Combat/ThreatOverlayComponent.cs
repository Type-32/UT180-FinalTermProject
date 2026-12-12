using System;
using System.Collections.Generic;
using System.Linq;
using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Effects;
using FinalTermProject.Content.Scripts.Enemies;
using FinalTermProject.Content.Scripts.Player;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Combat;

// to future self: "what hits me if I end my turn here?":
// - every cell an enemy would hit is tinted red on the floor (darker red under you if you're standing in one)
// - every enemy shows its hp, and a sword + damage above its head if it would hit you right now, like Slay the Spire
// - Incoming adds those up for the hud
public class ThreatOverlayComponent : NeoComponent
{
    public const string ExitTag = "exit";
    private const float TileInset = 3f;

    private sealed class EnemyLabels
    {
        public NeoObject Hp, Intent;
        public OutlinedTextComponent HpText, Damage;
        public NeoSpriteRenderer Sword;
    }

    private readonly HashSet<Point> _danger = new();
    private readonly List<NeoSpriteRenderer> _tiles = new();
    private readonly Dictionary<EnemyComponent, EnemyLabels> _labels = new();
    private readonly List<(NeoObject Flag, Vector2 Home)> _flags = new();
    private float _time;

    public PlayerComponent Player { get; init; }

    public int Incoming { get; private set; } // total damage before block if you end your turn rn
    public bool PlayerInDanger => Player.IsAttached && _danger.Contains(Player.Body.Cell);

    public override void OnStart()
    {
        Texture2D flag = Sprite("small_flag");
        foreach (NeoObject exit in ParentWorld.FindObjectsByTag(ExitTag).ToList())
        {
            NeoObject marker = ParentWorld.Instantiate("ExitFlag", new Transform(exit.Transform.Position) { Scale = new Vector2(2f) });
            marker.AddComponent(new NeoSpriteRenderer(RenderBus, flag) { Color = Palette.Green, Depth = Depths.Effect });
            _flags.Add((marker, exit.Transform.Position));
        }
    }

    public override void OnUpdate(GameTime gameTime)
    {
        _time += (float) gameTime.ElapsedGameTime.TotalSeconds;
        _danger.Clear();
        Incoming = 0;

        HashSet<EnemyComponent> seen = new();
        if (Player.IsAttached)
        {
            foreach (EnemyComponent enemy in ParentWorld.FindComponents<EnemyComponent>())
            {
                if (!enemy.IsAlive) continue; // (asking a brain for its cells also puts a brand new enemy on the grid)
                foreach (Point cell in enemy.Brain.DangerCells())
                {
                    _danger.Add(cell);
                }
                
                int hit = enemy.Brain.PredictHit(Player);
                Incoming += hit;
                seen.Add(enemy);
                UpdateLabels(enemy, hit);
            }
        }

        // labels of enemies that died (or the whole floor if you did)
        foreach (EnemyComponent gone in _labels.Keys.Where(e => !seen.Contains(e)).ToList())
        {
            _labels[gone].Hp.DestroyToQueue();
            _labels[gone].Intent.DestroyToQueue();
            _labels.Remove(gone);
        }

        UpdateTiles();

        foreach ((NeoObject flag, Vector2 home) in _flags)
        {
            flag.Transform.Position = home - new Vector2(0, 6 + MathF.Round(MathF.Sin(_time * 3f) * 2f));
        }
    }

    private void UpdateTiles()
    {
        float pulse = 0.5f + 0.5f * MathF.Sin(_time * 4f);
        int used = 0;
        
        if (Player.IsAttached)
        {
            Vector2 size = Player.Body.Grid.Layout.CellSize.ToVector2() - new Vector2(TileInset * 2);
            foreach (Point cell in _danger)
            {
                if (used == _tiles.Count)
                {
                    // a 1px sprite scaled up to the tile
                    NeoObject tile = ParentWorld.Instantiate("DangerTile", new Transform { Scale = size });
                    _tiles.Add(tile.AddComponent(new NeoSpriteRenderer(RenderBus, Sprite("1pixel_white")) { Depth = Depths.FloorOverlay }));
                }

                NeoSpriteRenderer sprite = _tiles[used++];
                sprite.ParentTransform.Position = Player.Body.Grid.CellToWorld(cell);
                sprite.Color = Palette.Red * ((cell == Player.Body.Cell) ? 0.30f + 0.15f * pulse : 0.16f);
                sprite.Enabled = true;
            }
        }
        
        for (int i = used; i < _tiles.Count; i++)
        {
            _tiles[i].Enabled = false;
        }
    }

    private void UpdateLabels(EnemyComponent enemy, int hit)
    {
        if (!_labels.TryGetValue(enemy, out EnemyLabels labels))
            _labels[enemy] = labels = MakeLabels();
        
        Vector2 center = enemy.ParentTransform.Position;

        HealthComponent health = enemy.Health;
        labels.HpText.Text = health.Hp.ToString();
        labels.HpText.Color = health.Hp * 2 <= health.MaxHp ? Palette.Peach : Palette.Text;
        labels.Hp.Transform.Position = Round(center + new Vector2(0, 21));

        labels.Sword.Enabled = labels.Damage.Visible = hit > 0;
        if (hit <= 0) return;

        string damage = hit.ToString();
        float swordWidth = labels.Sword.Texture.Width;
        float textWidth = ScreenUi.MonoFont.MeasureString(damage).X;
        float half = (swordWidth + 2 + textWidth) / 2f;
        labels.Sword.Anchor = new Vector2(half / swordWidth, 0.5f);
        labels.Damage.Text = damage;
        labels.Damage.Align = new Vector2((half - swordWidth - 2) / MathF.Max(textWidth, 1f), 0.5f);
        labels.Intent.Transform.Position = Round(center + new Vector2(10, -17 - MathF.Sin(_time * 6f) * 1.5f));
    }

    private EnemyLabels MakeLabels()
    {
        EnemyLabels labels = new()
        {
            Hp = ParentWorld.Instantiate("EnemyHp", new Transform()),
            Intent = ParentWorld.Instantiate("EnemyIntent", new Transform())
        };
        
        labels.HpText = labels.Hp.AddComponent<OutlinedTextComponent>();
        labels.Sword = labels.Intent.AddComponent(new NeoSpriteRenderer(RenderBus, Sprite("sword")) { Color = Palette.Red, Depth = Depths.Effect });
        labels.Damage = labels.Intent.AddComponent(new OutlinedTextComponent { Color = Palette.Red });
        
        return labels;
    }

    private Texture2D Sprite(string name) => Assets.Load<Texture2D>($"Sprites/{name}");

    private static Vector2 Round(Vector2 v) => new(MathF.Round(v.X), MathF.Round(v.Y));
}
