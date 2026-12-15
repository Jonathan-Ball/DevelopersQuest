using DevelopersQuest.Core.Characters;

namespace DevelopersQuest.Core.Stats
{
    public record AttributeModifier(AttributeType Target, double ModifierValue, ModifierType ModifierType);
}