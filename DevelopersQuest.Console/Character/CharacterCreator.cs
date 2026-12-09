using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace DevelopersQuest.Console.Character
{
    public class CharacterCreator
    {
        public const int StartingBonusPoints = 20;

        public Player Player { get; }

        public int AvailablePoints { get; private set; }

        public CharacterCreator(string name)
        {
            Player = new Player(name);
            AvailablePoints = StartingBonusPoints;
        }
        public bool IncreaseStat(Attribute attribute)
        {
            if (AvailablePoints <= 0)
                return false;

            if (!Player.BaseAttributes.TryIncrease(attribute))
                return false;

            AvailablePoints--;

            return true;
        }

        public bool DecreaseStat(Attribute attribute)
        {
            if (!Player.BaseAttributes.TryDecrease(attribute))
                return false;

            AvailablePoints++;

            return true;
        }

        public bool CanConfirm()
        {
            return AvailablePoints == 0;
        }
        public Player Create()
        {
            while (true)
            {
                System.Console.Write("Enter character name (or type 'exit' to return to main menu): ");
                string name = System.Console.ReadLine();
                if (name.ToLower() == "exit")
                {
                    return null;
                }
                if (string.IsNullOrWhiteSpace(name))
                {
                    System.Console.WriteLine("Character name cannot be empty. Please try again.");
                    continue;
                }

                // Remove characters like / \ : * ? " < > | so the file save doesn't crash
                string safeFileName = string.Join("_", name.Split(Path.GetInvalidFileNameChars()));
                string filePath = Path.Combine(Environment.CurrentDirectory, $"{safeFileName} - Player Saved.txt");

                // Optional: Prevent accidentally overwriting an existing player
                if (File.Exists(filePath))
                {
                    System.Console.WriteLine($"A character named '{name}' already exists. Please choose another name.");
                    continue;
                }

                Player newPlayer = new Player(name);

                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonText = JsonSerializer.Serialize(newPlayer, options);

                // Save to a .txt (or .json) file
                File.WriteAllText(filePath, jsonText);
                System.Console.WriteLine($"Character '{newPlayer.Name}' created successfully!");

                return newPlayer;
            }
        }

        public Player Load()
        {
            var currentDirectory = Environment.CurrentDirectory;
            var loadedPlayers = new List<Player>();

            // 1. First, loop through and load ALL files into the list
            foreach (string filePath in Directory.EnumerateFiles(currentDirectory, "*.txt"))
            {
                try
                {
                    string jsonText = File.ReadAllText(filePath);
                    var player = JsonSerializer.Deserialize<Player>(jsonText);

                    if (player != null)
                    {
                        loadedPlayers.Add(player);
                    }
                }
                catch (JsonException ex)
                {
                    System.Console.WriteLine($"Could not parse {Path.GetFileName(filePath)}: {ex.Message}");
                }
            }

            // 2. Now that all files are checked, see if we found any valid players
            if (loadedPlayers.Count == 0)
            {
                System.Console.WriteLine("No player save files found.");
                return null;
            }

            // 3. Display the selection menu ONCE
            Player selectedPlayer = null;

            while (selectedPlayer == null)
            {
                System.Console.WriteLine("\n--- Select a Player ---");

                for (int i = 0; i < loadedPlayers.Count; i++)
                {
                    System.Console.WriteLine($"{i + 1}. {loadedPlayers[i].Name}");
                }

                System.Console.Write("\nEnter the player number: ");
                string input = System.Console.ReadLine();

                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= loadedPlayers.Count)
                {
                    selectedPlayer = loadedPlayers[choice - 1];
                }
                else
                {
                    System.Console.WriteLine("Invalid selection. Please enter a valid number from the list.");
                }
            }

            System.Console.WriteLine($"\nLoaded {selectedPlayer.Name}!");

            // Safe check in case Inventory is null on a new save
            string inventoryText = selectedPlayer.Inventory != null
                ? string.Join(", ", selectedPlayer.Inventory)
                : "Empty";

            return selectedPlayer;
        }

        public Player Save()
        {
            string safeFileName = string.Join("_", Player.Id);
            string filePath = Path.Combine(Environment.CurrentDirectory, $"{safeFileName} - Player Saved.txt");

            if (File.Exists(filePath))
            {
                System.Console.WriteLine($"A character named '{Player.Name}' already exists. Please choose another name.");
                return null;
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonText = JsonSerializer.Serialize(Player, options);

            File.WriteAllText(filePath, jsonText);
            return Player;
        }
    }
}
