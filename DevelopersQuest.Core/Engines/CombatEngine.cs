
using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Items;
using DevelopersQuest.Core.Stats;

namespace DevelopersQuest.Core.Engines
{
    public class CombatEngine
    {

        public List<EquipmentItem> TestItems { get; set; } = new List<EquipmentItem>
        {
            //new Weapon
            //{
            //    Name = "Iron Sword",
            //    Description = "A basic iron sword.",
            //    Value = 25,
            //    Weight = 5,
            //    Rarity = Rarity.Common,
            //    CombatStatModifiers = new List<CombatStatModifier>
            //    {
            //        new CombatStatModifier
            //        {
            //            Target = CombatStatTargetType.AttackDamage,
            //            ModifierType = ModifierType.Flat,
            //            ModifierValue = 200
            //        }
            //    }
            //},
            //new Weapon
            //{
            //    Name = "Katana",
            //    Description = "A basic iron sword.",
            //    Value = 25,
            //    Weight = 5,
            //    Rarity = Rarity.Common,
            //    CombatStatModifiers = new List<CombatStatModifier>
            //    {
            //        new CombatStatModifier
            //        {
            //            Target = CombatStatTargetType.AttackDamage,
            //            ModifierType = ModifierType.Percentage,
            //            ModifierValue = 5
            //        }
            //    }
            //},
            //new Weapon
            //{
            //    Name = "Katana",
            //    Description = "A basic iron sword.",
            //    Value = 25,
            //    Weight = 5,
            //    Rarity = Rarity.Common,
            //    CombatStatModifiers = new List<CombatStatModifier>
            //    {
            //        new CombatStatModifier
            //        {
            //            Target = CombatStatTargetType.AttackDamage,
            //            ModifierType = ModifierType.Percentage,
            //            ModifierValue = 5
            //        }
            //    }
            //},
            new Armor
            {
                Name = "Helmet of Magic Warding",
                Description = "A basic magic resistance helmet.",
                Value = 1000,
                Weight = 10,
                Rarity = Rarity.Rare,
                CombatStatModifiers = new List<CombatStatModifier>
                {
                    new CombatStatModifier
                    {
                        Target = CombatStatTargetType.Armor,
                        ModifierType = ModifierType.Flat,
                        ModifierValue = 18
                    },
                    new CombatStatModifier
                    {
                        Target = CombatStatTargetType.MaxHealth,
                        ModifierType = ModifierType.Percentage,
                        ModifierValue = 5
                    },
                },
                AttributeModifiers = new List<AttributeModifier>
                {
                    new AttributeModifier
                    {
                        Target = Character.Attribute.Intelligence,
                        ModifierType = ModifierType.Flat,
                        ModifierValue = 10
                    },
                    new AttributeModifier
                    {
                        Target = Character.Attribute.Constitution,
                        ModifierType = ModifierType.Percentage,
                        ModifierValue = 10
                    },
                    new AttributeModifier
                    {
                        Target = Character.Attribute.Intelligence,
                        ModifierType = ModifierType.Percentage,
                        ModifierValue = 10
                    },
                }
            },
            new Armor
            {
                Name = "Helmet of Magic Warding",
                Description = "A basic magic resistance helmet.",
                Value = 1000,
                Weight = 10,
                Rarity = Rarity.Rare,
                CombatStatModifiers = new List<CombatStatModifier>
                {
                    new CombatStatModifier
                    {
                        Target = CombatStatTargetType.Armor,
                        ModifierType = ModifierType.Flat,
                        ModifierValue = 18
                    },
                    new CombatStatModifier
                    {
                        Target = CombatStatTargetType.MaxHealth,
                        ModifierType = ModifierType.Percentage,
                        ModifierValue = 5
                    },
                },
                AttributeModifiers = new List<AttributeModifier>
                {
                    new AttributeModifier
                    {
                        Target = Character.Attribute.Intelligence,
                        ModifierType = ModifierType.Flat,
                        ModifierValue = 10
                    },
                    new AttributeModifier
                    {
                        Target = Character.Attribute.Constitution,
                        ModifierType = ModifierType.Percentage,
                        ModifierValue = 10
                    },
                }
            }
        };

        public CalculatedCharacterStats CalculateStats(Character.Character character)
        {
            var characterStatCalculation = new CalculatedCharacterStats();
            if (character is null) return characterStatCalculation;

            // Apply equipment modifiers. should be getting this from equiped items in the invesntory but we test for now
            // TODO: implement equiped items that manipulate
            //var equipment = character.Equipment;
            var equipment = TestItems;

            TestItems.ForEach(i =>  character.Inventory.AddItem(i, 1));

            var calculatedAttributes = CalculateAttributeStatModifiers(character, equipment);
            var calculatedCombatStats = CalculateCombatStatModifiers(character, equipment);

            var wisdom = calculatedAttributes[Character.Attribute.Wisdom];
            var charisma = calculatedAttributes[Character.Attribute.Charisma];
            var strength = calculatedAttributes[Character.Attribute.Strength];
            var dexterity = calculatedAttributes[Character.Attribute.Dexterity];
            var constitution = calculatedAttributes[Character.Attribute.Constitution];
            var intelligence = calculatedAttributes[Character.Attribute.Intelligence];

            // TODO: better  calculationfull stop - better but review
            var health = CalculateHealth(constitution, calculatedCombatStats);
            var attackDamage = CalculateAttackDamage(strength, calculatedCombatStats);
            var abilityPower = CalculateAbilityPower(intelligence, calculatedCombatStats);
            var armor = CalculateArmor(calculatedCombatStats);
            var magicResist = CalculateMagicResistance(calculatedCombatStats);

            characterStatCalculation.Attributes = calculatedAttributes;
            characterStatCalculation.CombatStats = new CombatStats()
            {
                MaxHealth = health,
                AttackDamage = attackDamage,
                AbilityPower = abilityPower,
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

        private double CalculateAbilityPower(double intelligence, Dictionary<CombatStatTargetType, double> calculatedCombatStats)
        {
            const double intelligenceModifier = 2.25;

            var apPerIntelligence = intelligence * intelligenceModifier;

            return Math.Round(apPerIntelligence + calculatedCombatStats[CombatStatTargetType.AbilityPower]);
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

        private static Dictionary<Character.Attribute, double> CalculateAttributeStatModifiers(Character.Character character, List<EquipmentItem> equipment)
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
        private static Dictionary<CombatStatTargetType, double> CalculateCombatStatModifiers(Character.Character character, List<EquipmentItem> equipment)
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
