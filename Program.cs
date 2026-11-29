using System;

// dev shortcut: `dotnet run -- --floor 3` skips the start screen and drops straight into that floor
for (int i = 0; i < args.Length - 1; i++)
{
    if (args[i] == "--floor" && int.TryParse(args[i + 1], out int floor))
        FinalTermProject.FinalProject.DevStartFloor = floor;
}

using var game = new FinalTermProject.FinalProject();
game.Run();
