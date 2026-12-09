
using DevelopersQuest.Console.Character;
using DevelopersQuest.Console.Items;
using DevelopersQuest.Console.Stats;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Console.Engines
{
    public class CombatEngine
    {
        public Player? Player { get; internal set; }

        public Weapon TestWeapon{ get; set; } = new Weapon
        {
            Name = "Iron Sword",
            Description = "A basic iron sword.",
            Value = 25,
            Weight = 5,
            Rarity = Rarity.Common,
            CombatStatModifiers = new List<CombatStatModifier>
            {
                new CombatStatModifier
                {
                    Target = CombatStatTargetType.AttackDamage,
                    ModifierType = ModifierType.Flat,
                    ModifierValue = 10
                }
            }
        };

        public Weapon TestWeapon2 { get; set; } = new Weapon
        {
            Name = "Katana",
            Description = "A basic iron sword.",
            Value = 25,
            Weight = 5,
            Rarity = Rarity.Common,
            CombatStatModifiers = new List<CombatStatModifier>
            {
                new CombatStatModifier
                {
                    Target = CombatStatTargetType.AttackDamage,
                    ModifierType = ModifierType.Flat,
                    ModifierValue = 10
                },
                new CombatStatModifier
                {
                    Target = CombatStatTargetType.AttackDamage,
                    ModifierType = ModifierType.Percentage,
                    ModifierValue = 5
                }
            }
        };

        public Armor TestArmor { get; set; } = new Armor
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
        };

        public CombatStats CalculateStats(Character.Character character)
        {
            if (character is null) return new CombatStats();

            var attributes = character.BaseAttributes.Attributes.ToDictionary(x => x.Key, x => x.Value);
            var combatStatTarget = Enum.GetValues<CombatStatTargetType>().ToDictionary(x => x, x => 0.0d);

            combatStatTarget[CombatStatTargetType.MaxHealth] = character.MaxHealth;

            // Apply equipment modifiers. should be getting this from equiped items in the invesntory but we test for now
            var equipment = new List<EquipmentItem>()
            {
                TestArmor,
                TestWeapon,
                TestWeapon2
            };

            foreach (var item in equipment)
            {
                foreach (var attributeModifier in item.AttributeModifiers)
                {
                    switch (attributeModifier.ModifierType)
                    {
                        case ModifierType.Flat: 
                            attributes[attributeModifier.Target] += attributeModifier.ModifierValue;
                            break;
                        case ModifierType.Percentage:
                            break;
                        default:
                            throw new NotImplementedException($"ModifierType {attributeModifier.ModifierType} is not implemented.");
                    };
                }
            }

            foreach (var item in equipment)
            {
                foreach (var attributeModifier in item.AttributeModifiers)
                {
                    switch (attributeModifier.ModifierType)
                    {
                        case ModifierType.Flat:
                            break;
                        case ModifierType.Percentage:
                            var increase = (attributes[attributeModifier.Target] * (attributeModifier.ModifierValue / 100.0)) ;
                            attributes[attributeModifier.Target] += (int)Math.Ceiling(increase);
                            break;
                        default:
                            throw new NotImplementedException($"ModifierType {attributeModifier.ModifierType} is not implemented.");
                    };
                }
            }

            foreach (var item in equipment)
            {
                foreach (var combatStatModifier in item.CombatStatModifiers)
                {
                    switch (combatStatModifier.ModifierType)
                    {
                        case ModifierType.Flat:
                            combatStatTarget[combatStatModifier.Target] += combatStatModifier.ModifierValue;
                            break;
                        case ModifierType.Percentage:
                            break;
                        default:
                            throw new NotImplementedException($"ModifierType {combatStatModifier.ModifierType} is not implemented.");
                    };
                }
            }

            foreach (var item in equipment)
            {
                foreach (var combatStatModifier in item.CombatStatModifiers)
                {
                    switch (combatStatModifier.ModifierType)
                    {
                        case ModifierType.Flat:
                            break;
                        case ModifierType.Percentage:
                            var increase = (combatStatTarget[combatStatModifier.Target] * (combatStatModifier.ModifierValue / 100.0));
                            combatStatTarget[combatStatModifier.Target] += (int)Math.Ceiling(increase);
                            break;
                        default:
                            throw new NotImplementedException($"ModifierType {combatStatModifier.ModifierType} is not implemented.");
                    };
                }
            }
            // TODO: percentage aggregation
            // TODO: better health calculation, maybe constitution should be a multiplier to max health instead of a flat value / maybe not
            // TODO: better  calculationfull stop
            // TODO: implement equiped items that manipulate

            var wisdom = attributes[Character.Attribute.Wisdom];
            var charisma = attributes[Character.Attribute.Charisma];
            var strength = attributes[Character.Attribute.Strength];
            var dexterity = attributes[Character.Attribute.Dexterity];
            var constitution = attributes[Character.Attribute.Constitution];
            var intelligence = attributes[Character.Attribute.Intelligence];
            
            return new CombatStats()
            {
                MaxHealth = Math.Ceiling((strength / 4) + (constitution / 2) + combatStatTarget[CombatStatTargetType.MaxHealth]),
                AttackDamage = Math.Ceiling(((strength / 2) + (dexterity / 4)) + combatStatTarget[CombatStatTargetType.AttackDamage]),
                AbilityPower = Math.Ceiling(((intelligence / 2) + (wisdom / 4)) + combatStatTarget[CombatStatTargetType.AbilityPower]),
                Armor = Math.Ceiling(0 + combatStatTarget[CombatStatTargetType.Armor]),
                MagicResistance = Math.Ceiling(0 + combatStatTarget[CombatStatTargetType.MagicResistance])
            };
        }
    }
}
