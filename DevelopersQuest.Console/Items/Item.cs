namespace DevelopersQuest.Console.Items
{
    public abstract class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Value { get; set; }
        public double Weight { get; set; }
        public Rarity Rarity { get; set; }
    }

    public enum Rarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary
    }

    public abstract class EquipmentItem : Item
    {
        public List<CombatStatModifier> CombatStatModifiers { get; init; } = new List<CombatStatModifier>();
        public List<AttributeModifier> AttributeModifiers { get; init; } = new List<AttributeModifier>();
    }
}