using DevelopersQuest.Console;
using DevelopersQuest.Console.UI.Rendering;
using DevelopersQuest.Infrastructure.Persistence;

System.Console.WindowWidth = ConsoleLayout.Width;
System.Console.WindowHeight = ConsoleLayout.Height;

var saveDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DevelopersQuest", "Saves");

var playerRepository = new PlayerRepository(saveDirectory);

var game = new Game(playerRepository);

game.Launch();


