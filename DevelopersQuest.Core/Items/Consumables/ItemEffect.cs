using System.ComponentModel;

namespace DevelopersQuest.Core.Items.Consumables
{
    public enum EffectType
    {
        [Description("Restore Health")]
        RestoreHealth,
        [Description("Restore Mana")]
        RestoreMana,
        [Description("Poison")]
        Poisoned,
        [Description("Poison Resistance")]
        PoisonResistance
    }

    /// <summary>One thing a consumable does when used. Duration 0 means instant.</summary>
    public record ItemEffect(EffectType Type, double Amount, double DurationSeconds = 0);
}
