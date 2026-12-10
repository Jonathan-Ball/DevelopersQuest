//using DevelopersQuest.Console.Character;
//using DevelopersQuest.Console.Renderer;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Text.Json;
//using System.Xml.Linq;

//namespace DevelopersQuest.Console.Menus
//{
//    public class LoadCharacterMenu
//    {
//        private readonly LoadCharacterRenderer _renderer;

//        public LoadCharacterMenu()
//        {
//            _renderer = new LoadCharacterRenderer();
//        }

//        public Player? Run()
//        {
//            System.Console.Clear();

//            var currentDirectory = Environment.CurrentDirectory;
//            var loadedPlayers = new List<Player>();
//            LoadPlayers(currentDirectory, loadedPlayers);

//            if (loadedPlayers.Count == 0)
//            {
//                System.Console.WriteLine("No player save files found.");
//                return null;
//            }

//            int selectedIndex = 0;
//            var creator = new CharacterCreator();

//            while (true)
//            {
//                _renderer.Render(loadedPlayers, selectedIndex);

//                var key = System.Console.ReadKey(true).Key;

//                switch (key)
//                {
//                    case ConsoleKey.UpArrow:
//                        selectedIndex--;
//                        if (selectedIndex < 0)
//                            selectedIndex = loadedPlayers.Count - 1;
//                        break;
//                    case ConsoleKey.DownArrow:
//                        selectedIndex++;
//                        if (selectedIndex >= loadedPlayers.Count)
//                            selectedIndex = 0;
//                        break;
//                    case ConsoleKey.Enter:
//                        return loadedPlayers[selectedIndex];
//                    case ConsoleKey.Delete:
//                        var player = loadedPlayers[selectedIndex];
//                        creator.Delete(player);
//                        loadedPlayers.Clear();
//                        selectedIndex = 0;
//                        LoadPlayers(currentDirectory, loadedPlayers);
//                        break;
//                    case ConsoleKey.Escape:
//                        return null;
//                }
//            }
//        }

//        private static void LoadPlayers(string currentDirectory, List<Player> loadedPlayers)
//        {
//            foreach (string filePath in Directory.EnumerateFiles(currentDirectory, "*.txt"))
//            {
//                try
//                {
//                    string jsonText = File.ReadAllText(filePath);
//                    var player = JsonSerializer.Deserialize<Player>(jsonText);

//                    if (player != null) loadedPlayers.Add(player);
//                }
//                catch (JsonException ex)
//                {
//                    System.Console.WriteLine($"Could not parse {Path.GetFileName(filePath)}: {ex.Message}");
//                }
//            }
//        }
//    }
//}
