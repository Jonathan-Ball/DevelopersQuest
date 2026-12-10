using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace DevelopersQuest.Core.Character
{
    public class CharacterCreator
    {
        public const int StartingBonusPoints = 20;

        public Player Player { get; init; } = new Player();

        public int AvailablePoints { get; private set; } = StartingBonusPoints;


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
            return AvailablePoints == 0 && !string.IsNullOrWhiteSpace(Player.Name);
        }

        public Player Save()
        {
            //string safeFileName = string.Join("_", Player.Id);
            //string filePath = Path.Combine(Environment.CurrentDirectory, $"{safeFileName} - Player Saved.txt");

            //var options = new JsonSerializerOptions { WriteIndented = true };
            //string jsonText = JsonSerializer.Serialize(Player, options);

            //File.WriteAllText(filePath, jsonText);

            return Player;
        }

        public void Delete(Player player)
        {
            string safeFileName = string.Join("_", player.Id);
            string filePath = Path.Combine(Environment.CurrentDirectory, $"{safeFileName} - Player Saved.txt");

            if (!File.Exists(filePath))
            {
                System.Console.WriteLine($"A character named '{player.Name}' does not exist.");
                return;
            }

            System.Console.ForegroundColor = ConsoleColor.Red;
            System.Console.Write($"Are you sure you want to delete '{player.Name}'? (Y/N): ");
            var confirm = System.Console.ReadKey();
            if (confirm.Key == ConsoleKey.Y) File.Delete(filePath);
            
            return;
        }
    }
}
