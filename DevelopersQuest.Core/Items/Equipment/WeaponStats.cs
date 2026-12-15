using DevelopersQuest.Core.Characters;

namespace DevelopersQuest.Core.Items.Equipment
{
    /// <summary>
    /// What makes a weapon a weapon. Immutable: a unique changes it with a `with` expression,
    /// e.g. baseStats with { MinDamage = 950, MaxDamage = 1050 }.
    /// </summary>
    public sealed record WeaponStats(
        double MinDamage,
        double MaxDamage,
        WeaponHandedness Handedness = WeaponHandedness.OneHanded)
    {
        /// <summary>Used when comparing weapons, since a range can't be compared directly.</summary>
        public double AverageDamage => (MinDamage + MaxDamage) / 2.0;
    }
}