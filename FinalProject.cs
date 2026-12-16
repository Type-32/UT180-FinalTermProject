using FinalTermProject.Content.Scripts.Cards;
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
    public static readonly string[] Floors = { "floor1", "floor2", "floor3", "floor4", "floor5" };
    public bool Paused => StartScreen.Active || EndScreen.Active || PauseScreen.Active;
    public bool InFloor => WorldManager.LoadedWorlds.Count > 0;

    private bool _devFloorEntered;
    
    // note from self: NeoGame runs OnLoadContent BEFORE OnInitialize!!!!!!
    protected override void OnInitialize()
    {
        Window.Title = "Catppuccino Dungeons";

        new RunGameMan();
        new DeckGameMan();
        new AudioGameMan();
        if (DevScript.Seed is { } seed) DeckGameMan.Singleton.SetSeed(seed);

        SetViewportAspect(16, 9);
        LetterboxColor = Color.Black;
        ClearColor = Palette.Crust;
        WorldSamplerState = SamplerState.PointClamp; // crisp pixel art under camera zoom, this setting is similar to that of unity sprite filtering

        SetWindowSize(DevScript.WindowSize?.X ?? 960, DevScript.WindowSize?.Y ?? 540);
        if (!DevScript.Windowed) SetWindowMode(NeoWindowMode.BorderlessFullscreen);
    }

    protected override void OnLoadContent(ContentManager CM)
    {
        Controls.Init();
        CardLibrary.Load(Assets);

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

    // start fresh, usually from floor 1
    public void StartRun(int floor = 1)
    {
        RunGameMan.Singleton.ResetRun();
        DeckGameMan.Singleton.ResetDeck();
        EnterFloor(floor);
    }

    // floors count from 1
    public void EnterFloor(int floor)
    {
        StartScreen.Hide();
        EndScreen.Hide();
        PauseScreen.Hide();

        WorldManager.UnloadAll();
        RunGameMan.Singleton.SetFloor(floor);
        WorldManager.Load(Floors[floor - 1]);
    }

    // the exit tile
    public void AdvanceFloor()
    {
        int next = RunGameMan.Singleton.Floor + 1;
        if (next > Floors.Length) EndRun(true);
        else EnterFloor(next);
    }

    public void EndRun(bool won)
    {
        WorldManager.UnloadAll();
        PauseScreen.Hide();
        EndScreen.Show(won);
    }

    public void ShowMenu()
    {
        WorldManager.UnloadAll();
        EndScreen.Hide();
        PauseScreen.Hide();
        StartScreen.Show();
    }

    protected override void OnUpdate(GameTime gameTime)
    {
        // enter floor logic not in OnLoadContent because the run needs RunGameMan which is rollwood until OnInitialize is called, sadly
        if (DevScript.Floor is { } devFloor && !_devFloorEntered)
        {
            _devFloorEntered = true;
            StartRun(System.Math.Clamp(devFloor, 1, Floors.Length));
        }
        DevScript.Update(this);

        if (Controls.Pressed(Controls.Fullscreen))
            SetWindowMode(WindowMode == NeoWindowMode.Windowed ? NeoWindowMode.BorderlessFullscreen : NeoWindowMode.Windowed);

        if (Controls.Pressed(Controls.Pause) && InFloor && !StartScreen.Active && !EndScreen.Active) PauseScreen.Toggle();

        if (!Paused)
        {
            if (Controls.Pressed(Controls.DebugWin)) EndRun(true);
            else if (Controls.Pressed(Controls.DebugLose)) EndRun(false);
        }

        StartScreen.Update();
        EndScreen.Update();
    }

    protected override void OnDrawUI(SpriteBatch spriteBatch, GameTime gameTime)
    {
        DevScript.Draw(this);
    }
}
