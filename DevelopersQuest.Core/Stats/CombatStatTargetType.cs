using System.ComponentModel;

namespace DevelopersQuest.Core.Stats
{
    public enum CombatStatTargetType
    {
        [Description("Attack Damage")]
        AttackDamage,
        [Description("Magic Damage")]
        MagicDamage,
        [Description("Armour")]
        Armor,
        [Description("Magic Resistance")]
        MagicResistance,
        [Description("Max Health")]
        MaxHealth
    }
}
