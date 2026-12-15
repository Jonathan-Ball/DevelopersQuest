using DevelopersQuest.Core.Characters;

namespace DevelopersQuest.Core.Stats
{
    public class CalculatedCharacterStats
    {
        public Dictionary<AttributeType, double> Attributes { get; set; } = new();
        public CombatStats CombatStats { get; set; } = new();
    }
}
