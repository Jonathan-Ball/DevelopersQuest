using DevelopersQuest.Console.Stats;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Console.Character
{
    public abstract class Character
    {
        [JsonInclude]
        public Guid Id { get; private set; }
        [JsonInclude]
        public string Name { get; private set; }
        [JsonInclude]
        public int CurrentHealth { get; private set; }
        [JsonInclude]
        public int MaxHealth { get; private set; }
        [JsonInclude]
        public int Level { get; private set; }
        [JsonInclude]
        public int Experience { get; private set; }
        [JsonInclude]
        public CharacterAttributes BaseAttributes { get; private set; }
        [JsonInclude]
        public Inventory Inventory { get; private set; }

        public Character(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be empty.", nameof(name));
            }

            Name = name;
            CurrentHealth = 100;
            MaxHealth = 100;
            Level = 1;
            Experience = 0;
            Id = Guid.NewGuid();
            BaseAttributes = new CharacterAttributes();
        }

        public void TakeDamage(int damage)
        {
            CurrentHealth = Math.Max(0, CurrentHealth - damage);
        }

        public void Heal(int amount, int maxHealth)
        {
            CurrentHealth = Math.Min(maxHealth, CurrentHealth + amount);
        }
    }
}
