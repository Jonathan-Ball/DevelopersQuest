using DevelopersQuest.Core.Stats;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Core.Character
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
        [JsonIgnore]
        public double CarryCapacity => 30 + (BaseAttributes.Attributes[Attribute.Strength] * 2);
        [JsonInclude]
        public CharacterAttributes BaseAttributes { get; private set; }
        [JsonInclude]
        public Inventory Inventory { get; private set; }
        [JsonInclude]
        public Equipment Equipment { get; private set; }

        public Character()
        {
            Name = string.Empty;
            CurrentHealth = 100;
            MaxHealth = 100;
            Level = 1;
            Experience = 0;
            Id = Guid.NewGuid();
            BaseAttributes = new CharacterAttributes();
        }

        public void SetName(string name)
        {
            Name = name;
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
