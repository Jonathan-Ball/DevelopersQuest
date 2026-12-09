namespace DevelopersQuest.Console.Items
{
    public class CombatStatModifier
    {
        public CombatStatTargetType Target { get; init; }
        public double ModifierValue { get; init; }
        public ModifierType ModifierType { get; init; }
    }

    public enum CombatStatTargetType
    {
        AttackDamage,
        AbilityPower,
        Armor,
        MagicResistance,
        MaxHealth
    }

    public class AttributeModifier
    {
        public Character.Attribute Target { get; init; }
        public double ModifierValue { get; init; }
        public ModifierType ModifierType { get; init; }
    }

    public enum ModifierType
    {
        Flat,
        Percentage
    }
}