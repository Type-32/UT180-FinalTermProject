using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;
using NeoGameLib.NeoRendering;

namespace FinalTermProject.Content.Scripts.Levels;

// builds one floor's world. one of these is created by each floor world's builder, so reloading a floor rebuilds it from scratch
public class LevelManagerComponent : NeoComponent
{
    private readonly string _floor;

    public PlayerComponent Player { get; private set; }
    public CameraFollowComponent Camera { get; private set; }

    public LevelManagerComponent(string floor) : base()
    {
        _floor = floor;
    }

    public override void OnStart()
    {
        BuildPlaceholderFloor();

        // instantiation order = tick order: the camera follows after the player has moved, so it never lags a frame behind
        Player = ParentWorld
            .Instantiate("Player", new Transform())
            .AddComponent<PlayerComponent>();
        Camera = ParentWorld
            .Instantiate("Camera", new Transform())
            .AddComponent(new CameraFollowComponent() { Target = Player.ParentTransform });
    }

    // phase 1 only: a checkerboard so stepping is visible. phase 2 replaces this with the floor's neomap file
    private void BuildPlaceholderFloor()
    {
        Texture2D cell = Assets.Load<Texture2D>("Sprites/whitecell");

        for (int row = -4; row <= 4; row++)
        {
            for (int col = -7; col <= 7; col++)
            {
                NeoObject tile = ParentWorld.Instantiate($"Tile-{row}-{col}", new Transform(new Vector2(col, row) * PlayerComponent.CellSize));
                NeoSpriteRenderer renderer = tile.AddComponent(new NeoSpriteRenderer(RenderBus, cell));
                renderer.Color = (row + col) % 2 == 0 ? Palette.Base : Palette.Mantle;
                renderer.Depth = 1f; // higher depth draws earlier, so the floor sits behind the kitty
            }
        }
    }
}
