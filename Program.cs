// note to self: dev only flags (see Content/Scripts/Common/DevScript.cs), e.g. `dotnet run -- --floor 3 --windowed`
FinalTermProject.Content.Scripts.Common.DevScript.Parse(args);

using var game = new FinalTermProject.FinalProject();
game.Run();
