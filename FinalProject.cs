using FinalTermProject.Content.Scripts.Common;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Levels;
using FinalTermProject.Content.Scripts.Screens;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib;
using NeoGameLib.NeoGO;

namespace FinalTermProject;

public class FinalProject : NeoGame<FinalProject>
{
    // every floor is its own world, in the order the player goes through them
    public static readonly string[] Floors = { "floor1" };

    // set from the command line (see Program.cs). null = normal start
    public static int? DevStartFloor { get; set; }

    // true while a full-screen menu is up, gameplay components check this before reading input
    public bool Paused => StartScreen.Active || EndScreen.Active;

    // heads up: NeoGame runs OnLoadContent BEFORE OnInitialize, so nothing in OnLoadContent may touch the managers made here
    protected override void OnInitialize()
    {
        Window.Title = "Catppuccino Dungeons";

        new RunGameMan();

        SetViewportAspect(16, 9);
        LetterboxColor = Color.Black;
        ClearColor = Palette.Crust;
        WorldSamplerState = SamplerState.PointClamp; // crisp pixel art under camera zoom

        SetWindowSize(960, 540); // the size F11 falls back to. 1x of the reference view
        SetWindowMode(NeoWindowMode.BorderlessFullscreen);
    }

    protected override void OnLoadContent(ContentManager CM)
    {
        Controls.Init();

        foreach (string floor in Floors)
        {
            WorldManager.CreateWorld(floor, world =>
            {
                world.Instantiate("LevelManager", new Transform())
                    .AddComponent(new LevelManagerComponent(floor));
            });
        }

        StartScreen.Show();
    }

    // a fresh run from floor 1. used by Play and Restart
    public void StartRun()
    {
        RunGameMan.Singleton.ResetRun();
        EnterFloor(1);
    }

    // floors count from 1. unloading destroys the old floor, loading rebuilds the new one from its builder
    public void EnterFloor(int floor)
    {
        StartScreen.Hide();
        EndScreen.Hide();

        WorldManager.UnloadAll();
        RunGameMan.Singleton.SetFloor(floor);
        WorldManager.Load(Floors[floor - 1]);
    }

    public void EndRun(bool won)
    {
        WorldManager.UnloadAll();
        EndScreen.Show(won);
    }

    public void ShowMenu()
    {
        WorldManager.UnloadAll();
        EndScreen.Hide();
        StartScreen.Show();
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        // here and not in OnLoadContent because the run needs RunGameMan, which doesn't exist until OnInitialize
        if (DevStartFloor is int devFloor)
        {
            DevStartFloor = null;
            RunGameMan.Singleton.ResetRun();
            EnterFloor(System.Math.Clamp(devFloor, 1, Floors.Length));
        }

        if (Controls.Pressed(Controls.Fullscreen))
            SetWindowMode(WindowMode == NeoWindowMode.Windowed ? NeoWindowMode.BorderlessFullscreen : NeoWindowMode.Windowed);

        if (!Paused)
        {
            // temporary, removed in phase 8
            if (Controls.Pressed(Controls.DebugWin)) EndRun(true);
            else if (Controls.Pressed(Controls.DebugLose)) EndRun(false);
        }

        StartScreen.Update();
        EndScreen.Update();
    }
}
