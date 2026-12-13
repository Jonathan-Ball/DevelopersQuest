
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Engines
{
    public class CombatEngine
    {

        // Swap for character.Equipment once equipping is wired up.
        public IReadOnlyList<EquipmentItem> TestItems { get; } = CreateTestItems();

        private static List<EquipmentItem> CreateTestItems()
        {
            // Start from the catalog template, then customise it like a rolled/enchanted item.
            var warding = (EquipmentItem)ItemCatalog.Create(ItemType.IronHelmet);

            warding.Name = "Helmet of Magic Warding";
            warding.Description = "A basic magic resistance helmet.";
            warding.Rarity = Rarity.Rare;
            warding.Value = 1000;

            // The Iron Helmet template already gives +8 armor, so +10 here makes 18 total.
            warding.CombatStatModifiers.Add(new(CombatStatTargetType.Armor, 10, ModifierType.Flat));
            warding.CombatStatModifiers.Add(new(CombatStatTargetType.MaxHealth, 5, ModifierType.Percentage));

            warding.AttributeModifiers.Add(new(Character.Attribute.Intelligence, 10, ModifierType.Flat));
            warding.AttributeModifiers.Add(new(Character.Attribute.Constitution, 10, ModifierType.Percentage));
            warding.AttributeModifiers.Add(new(Character.Attribute.Intelligence, 10, ModifierType.Percentage));

            return [warding];
        }

        public CalculatedCharacterStats CalculateStats(Character.Character character)
        {
            var characterStatCalculation = new CalculatedCharacterStats();
            if (character is null) return characterStatCalculation;

            // Apply equipment modifiers. should be getting this from equiped items in the invesntory but we test for now
            // TODO: character.Equipment once equipping works
            var items = TestItems.ToList();

            var calculatedAttributes = CalculateAttributeStatModifiers(character, items);
            var calculatedCombatStats = CalculateCombatStatModifiers(character, items);

            var wisdom = calculatedAttributes[Character.Attribute.Wisdom];
            var charisma = calculatedAttributes[Character.Attribute.Charisma];
            var strength = calculatedAttributes[Character.Attribute.Strength];
            var dexterity = calculatedAttributes[Character.Attribute.Dexterity];
            var constitution = calculatedAttributes[Character.Attribute.Constitution];
            var intelligence = calculatedAttributes[Character.Attribute.Intelligence];

            // TODO: better  calculationfull stop - better but review
            var health = CalculateHealth(constitution, calculatedCombatStats);
            var attackDamage = CalculateAttackDamage(strength, calculatedCombatStats);
            var magicDamage = CalculateMagicDamage(intelligence, calculatedCombatStats);
            var armor = CalculateArmor(calculatedCombatStats);
            var magicResist = CalculateMagicResistance(calculatedCombatStats);

            characterStatCalculation.Attributes = calculatedAttributes;
            characterStatCalculation.CombatStats = new CombatStats()
            {
                MaxHealth = health,
                AttackDamage = attackDamage,
                MagicDamage = magicDamage,
                Armor = armor,
                MagicResistance = magicResist
            };

            return characterStatCalculation;
        }

        private double CalculateMagicResistance(Dictionary<CombatStatTargetType, double> calculatedCombatStats)
        {
            return Math.Round(0 + calculatedCombatStats[CombatStatTargetType.MagicResistance]);
        }

        private double CalculateArmor(Dictionary<CombatStatTargetType, double> calculatedCombatStats)
        {
            return Math.Round(0 + calculatedCombatStats[CombatStatTargetType.Armor]);
        }

        private double CalculateMagicDamage(double intelligence, Dictionary<CombatStatTargetType, double> calculatedCombatStats)
        {
            const double intelligenceModifier = 2.25;

            var apPerIntelligence = intelligence * intelligenceModifier;

            return Math.Round(apPerIntelligence + calculatedCombatStats[CombatStatTargetType.MagicDamage]);
        }

        private double CalculateAttackDamage(double strength, Dictionary<CombatStatTargetType, double> calculatedCombatStats)
        {
            const double strengthModifier = 1.5;

            var attackDamagePerStrength = strength * strengthModifier;

            return Math.Round(attackDamagePerStrength + calculatedCombatStats[CombatStatTargetType.AttackDamage]);
        }

        private double CalculateHealth(double constitution, Dictionary<CombatStatTargetType, double> calculatedCombatStats)
        {
            const double constitutionModifier = 3.0;

            var healthPerConstitution = constitution * constitutionModifier;

            return Math.Round(healthPerConstitution + calculatedCombatStats[CombatStatTargetType.MaxHealth]);
        }

        private static Dictionary<Character.Attribute, double> CalculateAttributeStatModifiers(Character.Character character, IReadOnlyList<EquipmentItem> equipment)
        {
            var attributes = character.BaseAttributes.Attributes.ToDictionary(x => x.Key, x => x.Value);

            var flatModifiers = equipment.SelectMany(item => item.AttributeModifiers.Where(y => y.ModifierType == ModifierType.Flat));
            var percentageModifiers = equipment.SelectMany(item => item.AttributeModifiers.Where(y => y.ModifierType == ModifierType.Percentage));
            var aggregatedModifiers = percentageModifiers.GroupBy(x => x.Target).ToDictionary(group => group.Key, group => group.Sum(x => x.ModifierValue));

            foreach (var modifier in flatModifiers)
            {
                attributes[modifier.Target] += modifier.ModifierValue;
            }

            foreach (var modifier in aggregatedModifiers)
            {
                var increase = (attributes[modifier.Key] * (modifier.Value / 100.0));
                attributes[modifier.Key] += (int)Math.Round(increase);
            }

            return attributes;
        }
        private static Dictionary<CombatStatTargetType, double> CalculateCombatStatModifiers(Character.Character character, IReadOnlyList<EquipmentItem> equipment)
        {
            var combatStatTarget = Enum.GetValues<CombatStatTargetType>().ToDictionary(x => x, x => 0.0d);

            combatStatTarget[CombatStatTargetType.MaxHealth] = character.MaxHealth;

            var flatModifiers = equipment.SelectMany(item => item.CombatStatModifiers.Where(y => y.ModifierType == ModifierType.Flat));
            var percentageModifiers = equipment.SelectMany(item => item.CombatStatModifiers.Where(y => y.ModifierType == ModifierType.Percentage));
            var aggregatedModifiers = percentageModifiers.GroupBy(x => x.Target).ToDictionary(group => group.Key, group => group.Sum(x => x.ModifierValue));

            foreach (var modifier in flatModifiers)
            {
                combatStatTarget[modifier.Target] += modifier.ModifierValue;
            }

            foreach (var modifier in aggregatedModifiers)
            {
                var increase = (combatStatTarget[modifier.Key] * (modifier.Value / 100.0));
                combatStatTarget[modifier.Key] += (int)Math.Round(increase);
            }

            return combatStatTarget;
        }
    }
}
