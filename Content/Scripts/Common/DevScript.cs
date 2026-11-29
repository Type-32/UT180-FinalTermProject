using System;
using System.IO;
using FinalTermProject.Content.Scripts.GameManagers;
using FinalTermProject.Content.Scripts.Player;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using NeoGameLib.NeoGO;

namespace FinalTermProject.Content.Scripts.Common;

// command-line test driver, so a floor can be checked without anyone touching the keyboard:
//   --floor N        start on floor N instead of the menu
//   --moves UULRD    steps fed straight to the player, one every few frames (U/D/L/R)
//   --shot out.png   after the moves settle, save the frame as a png and quit
//   --windowed       stay in the 960x540 window instead of going fullscreen
// each step prints "step L: (12,10) -> (11,10) moved, floor 5" to stdout
public static class DevScript
{
    private const int FramesPerStep = 10;
    private const int SettleFrames = 45;

    private static string _moves = "";
    private static int _next, _wait;
    private static bool _shotQueued;

    public static int? Floor { get; private set; }
    public static string ShotPath { get; private set; }
    public static bool Windowed { get; private set; }
    public static bool Active => Floor is not null || ShotPath is not null || _moves.Length > 0;

    public static void Parse(string[] args)
    {
        for (int i = 0; i < args.Length; i++)
        {
            string value = i + 1 < args.Length ? args[i + 1] : "";
            switch (args[i])
            {
                case "--floor" when int.TryParse(value, out int floor): Floor = floor; i++; break;
                case "--moves": _moves = value.ToUpperInvariant(); i++; break;
                case "--shot": ShotPath = Path.GetFullPath(value); i++; break;
                case "--windowed": Windowed = true; break;
            }
        }
    }

    // called every update by the game, after it's entered the start floor
    public static void Update(FinalProject game)
    {
        if (!Active || _shotQueued) return;
        if (_wait-- > 0) return;

        if (_next < _moves.Length)
        {
            PlayerComponent player = FindPlayer(game);
            if (player is null) return; // the floor builds on its first tick, so the player shows up a frame after the world loads

            char move = _moves[_next++];
            Point dir = move switch { 'U' => new(0, -1), 'D' => new(0, 1), 'L' => new(-1, 0), 'R' => new(1, 0), _ => Point.Zero };
            if (dir == Point.Zero)
            {
                Console.WriteLine($"step {move}: skipped (unknown move)");
            }
            else
            {
                Point from = player.Body.Cell;
                bool moved = player.Step(dir);
                // the player may have just left the floor through an exit, so look it up again
                PlayerComponent now = FindPlayer(game);
                Console.WriteLine($"step {move}: ({from.X},{from.Y}) -> ({now?.Body.Cell.X},{now?.Body.Cell.Y}) {(moved ? "moved" : "blocked")}, floor {RunGameMan.Singleton.Floor}");
            }
            _wait = FramesPerStep;
            return;
        }

        if (ShotPath is null) return;
        _wait = SettleFrames;
        _shotQueued = true;
        _settle = SettleFrames;
    }

    private static int _settle;

    // called from OnDrawUI: the world and canvases are in the back buffer by then
    public static void Draw(FinalProject game)
    {
        if (!_shotQueued || _settle-- > 0) return;

        GraphicsDevice device = game.GraphicsDevice;
        int w = device.PresentationParameters.BackBufferWidth, h = device.PresentationParameters.BackBufferHeight;
        Color[] pixels = new Color[w * h];
        device.GetBackBufferData(pixels);
        using (Texture2D frame = new(device, w, h))
        {
            frame.SetData(pixels);
            Directory.CreateDirectory(Path.GetDirectoryName(ShotPath)!);
            using FileStream file = File.Create(ShotPath);
            frame.SaveAsPng(file, w, h);
        }

        PlayerComponent player = FindPlayer(game);
        Console.WriteLine($"shot {ShotPath}: floor {RunGameMan.Singleton.Floor}, player at ({player?.Body.Cell.X},{player?.Body.Cell.Y}), end screen {(Screens.EndScreen.Active ? "up" : "down")}");
        game.Exit();
    }

    private static PlayerComponent FindPlayer(FinalProject game)
    {
        foreach (NeoWorld world in game.WorldManager.LoadedWorlds)
            if (world.FindComponent<PlayerComponent>() is { } player) return player;
        return null;
    }
}
