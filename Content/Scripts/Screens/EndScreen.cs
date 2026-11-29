using FinalTermProject.Content.Scripts.Common;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.Screens;

// game over and win are the same screen with different words
public static class EndScreen
{
    private static NeoCanvas _canvas;
    private static NeoLabel _title, _subtitle;

    public static bool Active { get; private set; }

    public static void Show(bool won)
    {
        _canvas ??= Build();

        _title.Text = won ? "You made it out!" : "You fainted...";
        _title.Color = won ? Palette.Green : Palette.Red;
        _subtitle.Text = won ? "the dungeon is behind you. time for a coffee." : "the dungeon keeps your cards.";

        if (Active) return;
        _canvas.Subscribe();
        Active = true;
    }

    public static void Hide()
    {
        if (!Active) return;

        _canvas.Unsubscribe();
        Active = false;
    }

    public static void Update()
    {
        if (Active && Controls.Pressed(Controls.Confirm)) FinalProject.Singleton.StartRun();
    }

    private static NeoCanvas Build()
    {
        NeoCanvas canvas = ScreenUi.Canvas(order: 10);
        canvas.Children.Add(ScreenUi.Backdrop(Palette.Crust));
        canvas.Children.Add(_title = ScreenUi.Title("", Palette.Text, 0.3f));
        canvas.Children.Add(_subtitle = ScreenUi.Text("", Palette.Overlay1, 0.42f));
        canvas.Children.Add(ScreenUi.Menu(0.55f,
            ScreenUi.Button("Restart", () => FinalProject.Singleton.StartRun()),
            ScreenUi.Button("Main Menu", () => FinalProject.Singleton.ShowMenu())));
        canvas.Children.Add(ScreenUi.Text("Enter - restart", Palette.Surface2, 0.93f));
        return canvas;
    }
}
