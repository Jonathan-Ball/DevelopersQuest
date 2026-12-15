using DevelopersQuest.Core.Characters;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Core.Stats
{
    public class CharacterAttributes
    {

        public const double BaseValue = 1;
        public const double MaxValue = 100;
        [JsonInclude]
        public Dictionary<AttributeType, double> Attributes 
        {
            get; 
            private set;
        }

        public CharacterAttributes()
        {
            Attributes = Enum.GetValues<AttributeType>().ToDictionary(attribute => attribute, attribute => BaseValue);
        }

        public double GetValue(AttributeType attribute)
        {
            return Attributes[attribute];
        }

        public bool TryIncrease(AttributeType attribute)
        {
            if (!Attributes.TryGetValue(attribute, out double value))
                return false;

            if (value >= MaxValue)
                return false;

            Attributes[attribute] = ++value;
            return true;
        }

        public bool TryDecrease(AttributeType attribute)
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
