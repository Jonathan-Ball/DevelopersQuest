using DevelopersQuest.Console.Character;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Console.Stats
{
    public class CharacterAttributes
    {

        public const double BaseValue = 0;
        public const double MaxValue = 100;
        [JsonInclude]
        public Dictionary<Character.Attribute, double> Attributes 
        {
            get; 
            private set;
        }

        public CharacterAttributes()
        {
            Attributes = Enum.GetValues<Character.Attribute>().ToDictionary(attribute => attribute, attribute => BaseValue);
        }

        public double GetValue(Character.Attribute attribute)
        {
            return Attributes[attribute];
        }

        public bool TryIncrease(Character.Attribute attribute)
        {
            if (!Attributes.TryGetValue(attribute, out double value))
                return false;

            if (value >= MaxValue)
                return false;

            Attributes[attribute] = ++value;
            return true;
        }

        public bool TryDecrease(Character.Attribute attribute)
        {
            if (!Attributes.TryGetValue(attribute, out double value))
                return false;

            if (value <= BaseValue)
                return false;

            Attributes[attribute] = --value;
            return true;
        }
    }
}
