using DevelopersQuest.Console;
using DevelopersQuest.Infrastructure.Persistence;
using DevelopersQuest.Rendering.Terminal;
using System.Text;

System.Console.OutputEncoding = new UTF8Encoding(false);   // lets the quadrant blocks through instead of "?"

System.Console.WindowWidth = ConsoleLayout.Width;
System.Console.WindowHeight = ConsoleLayout.Height;

var saveDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DevelopersQuest", "Saves");

var playerRepository = new PlayerRepository(saveDirectory);

var game = new Game(playerRepository);

game.Launch();


