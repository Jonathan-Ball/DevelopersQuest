using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace DevelopersQuest.Core.Stats
{
    public enum CombatStatType
    {
        [Description("Max Health")]
        MaxHealth,
        [Description("Attack Damage")]
        AttackDamage,
        [Description("Ability Power")]
        AbilityPower,
        [Description("Armor")]
        Armor,
        [Description("Magic Resistance")]
        MagicResistance
    }
}
