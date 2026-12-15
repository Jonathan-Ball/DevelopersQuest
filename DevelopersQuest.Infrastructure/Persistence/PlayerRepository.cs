using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace DevelopersQuest.Infrastructure.Persistence
{
    public class PlayerRepository : IPlayerRepository
    {
        private readonly string _saveDirectory;
        private readonly JsonSerializerOptions _jsonOptions = new();

        public PlayerRepository(string saveDirectory)
        {
            _saveDirectory = saveDirectory;

            Directory.CreateDirectory(_saveDirectory);
        }

        // JSON file implementation
        public bool Delete(Guid playerId)
        {
            string filePath = GetFilePath(playerId);

            if (!File.Exists(filePath)) return false;

            File.Delete(filePath);

            return true;
        }

        public Player? Load(Guid playerId)
        {
            string filePath = GetFilePath(playerId);

            if (!File.Exists(filePath)) return null;

            string json = File.ReadAllText(filePath);

            return JsonSerializer.Deserialize<Player>(json, _jsonOptions);

        }

        public List<Player> LoadAll()
        {
            var players = new List<Player>();

            foreach (string filePath in Directory.GetFiles(_saveDirectory, "*.json"))
            {
                string json = File.ReadAllText(filePath);

                var player = JsonSerializer.Deserialize<Player>(json, _jsonOptions);

                if (player != null)
                {
                    players.Add(player);
                }
            }

            return players;

        }

        public void Save(Player player)
        {
            string filePath = GetFilePath(player.Id);

            string json = JsonSerializer.Serialize(player, _jsonOptions);

            File.WriteAllText(filePath, json);
        }

        private string GetFilePath(Guid id)
        {
            return Path.Combine(_saveDirectory, $"{id}.json");
        }
    }
}
