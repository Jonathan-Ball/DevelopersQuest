using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Core.Stats
{
    public class CalculatedCharacterStats
    {
        public Dictionary<Character.Attribute, double> Attributes { get; set; } = new();
        public CombatStats CombatStats { get; set; } = new();
    }
}
