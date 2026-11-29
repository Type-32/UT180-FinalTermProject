using FinalTermProject.Content.Scripts.Common;
using NeoGameLib.NeoUI.Elements;

namespace FinalTermProject.Content.Scripts.Screens;

public static class StartScreen
{
    private static NeoCanvas _canvas;

    public static bool Active { get; private set; }

    public static void Show()
    {
        if (Active) return;

        _canvas ??= Build();
        _canvas.Subscribe();
        Active = true;
    }

    public static void Hide()
    {
        if (!Active) return;

        _canvas.Unsubscribe();
        Active = false;
    }

    // keyboard shortcut, the buttons handle the mouse themselves
    public static void Update()
    {
        if (Active && Controls.Pressed(Controls.Confirm)) FinalProject.Singleton.StartRun();
    }

    private static NeoCanvas Build()
    {
        NeoCanvas canvas = ScreenUi.Canvas(order: 10);
        canvas.Children.Add(ScreenUi.Backdrop(Palette.Crust));
        canvas.Children.Add(ScreenUi.Title("Catppuccino Dungeons", Palette.Lavender, 0.3f));
        canvas.Children.Add(ScreenUi.Text("a card-crawling kitty", Palette.Overlay1, 0.42f));
        canvas.Children.Add(ScreenUi.Menu(0.55f,
            ScreenUi.Button("Play", () => FinalProject.Singleton.StartRun()),
            ScreenUi.Button("Quit", () => FinalProject.Singleton.Exit())));
        canvas.Children.Add(ScreenUi.Text("Enter - play     F11 - fullscreen", Palette.Surface2, 0.93f));
        return canvas;
    }
}
