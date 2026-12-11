using DevelopersQuest.Console;
using DevelopersQuest.Infrastructure.Persistence;

System.Console.WindowWidth = 160;
System.Console.WindowHeight = 45;

var saveDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DevelopersQuest", "Saves");

var playerRepository = new PlayerRepository(saveDirectory);

var game = new Game(playerRepository);

game.Launch();


