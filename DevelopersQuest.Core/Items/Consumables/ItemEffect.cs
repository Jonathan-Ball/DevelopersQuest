namespace DevelopersQuest.Core.Items.Consumables
{
    public enum EffectType
    {
        RestoreHealth,
        RestoreMana,
        Poisoned,
        PoisonResistance
    }

    /// <summary>One thing a consumable does when used. Duration 0 means instant.</summary>
    public record ItemEffect(EffectType Type, double Amount, double DurationSeconds = 0);
}