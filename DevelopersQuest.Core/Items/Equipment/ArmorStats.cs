namespace DevelopersQuest.Core.Items.Equipment
{
    /// <summary>What makes armour armour. Most pieces have 0 magic resist.</summary>
    public sealed record ArmorStats(double Armor, double MagicResist = 0);
}