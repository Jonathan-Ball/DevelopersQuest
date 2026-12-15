using DevelopersQuest.Core.Stats;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Core.Characters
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
        public CharacterAttributes BaseAttributes { get; private set; }
        

        public Character()
        {
            Name = string.Empty;
            CurrentHealth = 100;
            MaxHealth = 100;
            Level = 1;
            Id = Guid.NewGuid();
            BaseAttributes = new CharacterAttributes();
        }

        public void SetName(string name)
        {
            Name = name;
        }
    }
}
