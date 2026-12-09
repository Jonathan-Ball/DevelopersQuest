namespace DevelopersQuest.Console.Engines
{
    public class EngineMaster
    {
        public CombatEngine CombatEngine { get; set; } = new CombatEngine();
        public InventoryEngine InventoryEngine { get; set; } = new InventoryEngine();
        public EquipmentEngine EquipmentEngine { get; set; } = new EquipmentEngine();
        public MarketEngine MarketEngine { get; set; } = new MarketEngine();
    }
}