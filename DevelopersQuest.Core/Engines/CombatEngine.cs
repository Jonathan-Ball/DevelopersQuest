
using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Engines
{
    public class CombatEngine
    {
        public CalculatedCharacterStats CalculateStats(Character character)
        {
            var characterStatCalculation = new CalculatedCharacterStats();
            if (character is null) return characterStatCalculation;

            var items = new List<EquipmentItem>();
            if (character is Humanoid humanoid) items = humanoid.Equipment.EquippedItems.ToList();

            var calculatedAttributes = CalculateAttributeStatModifiers(character, items);
            var calculatedCombatStats = CalculateCombatStatModifiers(character, items);

            var wisdom = calculatedAttributes[AttributeType.Wisdom];
            var charisma = calculatedAttributes[AttributeType.Charisma];
            var strength = calculatedAttributes[AttributeType.Strength];
            var dexterity = calculatedAttributes[AttributeType.Dexterity];
            var constitution = calculatedAttributes[AttributeType.Constitution];
            var intelligence = calculatedAttributes[AttributeType.Intelligence];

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

        private static Dictionary<AttributeType, double> CalculateAttributeStatModifiers(Character character, IReadOnlyList<EquipmentItem> equipment)
        {
            var attributes = character.BaseAttributes.Attributes.ToDictionary(x => x.Key, x => x.Value);

            var flatModifiers = equipment.SelectMany(item => item.BonusAttributeModifiers.Where(y => y.ModifierType == ModifierType.Flat));
            var percentageModifiers = equipment.SelectMany(item => item.BonusAttributeModifiers.Where(y => y.ModifierType == ModifierType.Percentage));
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
        private static Dictionary<CombatStatTargetType, double> CalculateCombatStatModifiers(Character character, IReadOnlyList<EquipmentItem> equipment)
        {
            var combatStatTarget = Enum.GetValues<CombatStatTargetType>().ToDictionary(x => x, x => 0.0d);

            combatStatTarget[CombatStatTargetType.MaxHealth] = character.MaxHealth;

            var flatModifiers = equipment.SelectMany(item => item.BonusCombatStatModifiers.Where(y => y.ModifierType == ModifierType.Flat));
            var percentageModifiers = equipment.SelectMany(item => item.BonusCombatStatModifiers.Where(y => y.ModifierType == ModifierType.Percentage));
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
