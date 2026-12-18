using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Engines;
using DevelopersQuest.Core.Items.Equipment;
using DevelopersQuest.Core.Stats;
using static DevelopersQuest.Tests.Items.TestItems;

namespace DevelopersQuest.Tests.Engines;

/// <summary>
/// Pins down CombatEngine's current formulas:
///   Max Health    = Constitution x 3   + (Character.MaxHealth + bonuses)
///   Attack Damage = Strength x 1.5     + bonuses
///   Magic Damage  = Intelligence x 2.25 + bonuses
///   Armour / Magic Resist = bonuses only (base stats not wired in yet - see the skipped tests)
/// Attribute values are chosen so nothing lands on .5: Math.Round rounds .5 to the nearest
/// EVEN number by default (16.5 -> 16, 17.5 -> 18), which would make tests confusing.
/// </summary>
public class CombatEngineTests
{
    private readonly CombatEngine _engine = new();

    // --- Naked character: attributes only ----------------------------------------------

    [Fact]
    public void CalculateStats_NakedCharacter_UsesAttributeFormulas()
    {
        var player = PlayerWith(strength: 10, constitution: 10, intelligence: 4);

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(130.0, stats.MaxHealth);     // 10 x 3 + 100 base
        Assert.Equal(15.0, stats.AttackDamage);   // 10 x 1.5
        Assert.Equal(9.0, stats.MagicDamage);     // 4 x 2.25
        Assert.Equal(0.0, stats.Armor);
        Assert.Equal(0.0, stats.MagicResistance);
    }

    [Fact]
    public void CalculateStats_NakedCharacter_AttributesMatchBaseAttributes()
    {
        var player = PlayerWith(strength: 10, constitution: 7);

        CalculatedCharacterStats result = _engine.CalculateStats(player);

        Assert.Equal(player.BaseAttributes.Attributes, result.Attributes);
    }

    [Fact]
    public void CalculateStats_NonHumanoid_IgnoresEquipmentAndStillWorks()
    {
        var creature = new TestCreature();

        CombatStats stats = _engine.CalculateStats(creature).CombatStats;

        Assert.Equal(103.0, stats.MaxHealth);     // Constitution 1 x 3 + 100
        Assert.Equal(0.0, stats.Armor);
    }

    [Fact]
    public void CalculateStats_NullCharacter_ReturnsEmptyStats()
    {
        CalculatedCharacterStats result = _engine.CalculateStats(null!);

        Assert.Empty(result.Attributes);
        Assert.Equal(0.0, result.CombatStats.MaxHealth);
        Assert.Equal(0.0, result.CombatStats.AttackDamage);
    }

    // --- Attribute bonuses from equipment ----------------------------------------------

    [Fact]
    public void FlatAttributeBonus_IsAddedToTheAttribute()
    {
        var player = PlayerWith(strength: 10);
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Flat)));

        CalculatedCharacterStats result = _engine.CalculateStats(player);

        Assert.Equal(20.0, result.Attributes[AttributeType.Strength]);
        Assert.Equal(30.0, result.CombatStats.AttackDamage);   // 20 x 1.5
    }

    [Fact]
    public void PercentageAttributeBonus_ScalesTheAttribute()
    {
        var player = PlayerWith(strength: 20);
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Percentage)));

        CalculatedCharacterStats result = _engine.CalculateStats(player);

        Assert.Equal(22.0, result.Attributes[AttributeType.Strength]);
        Assert.Equal(33.0, result.CombatStats.AttackDamage);   // 22 x 1.5
    }

    [Fact]
    public void FlatBonuses_AreAppliedBeforePercentages()
    {
        // (10 + 10) x 1.10 = 22. Percentage-first would be 10 x 1.10 + 10 = 21.
        var player = PlayerWith(strength: 10);
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Flat)));
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Percentage)));

        CalculatedCharacterStats result = _engine.CalculateStats(player);

        Assert.Equal(22.0, result.Attributes[AttributeType.Strength]);
    }

    [Fact]
    public void PercentageBonuses_FromSeveralItems_AddTogether_NotMultiply()
    {
        // Additive: 100 x (1 + 0.5 + 0.5) = 200. Multiplicative would be 100 x 1.5 x 1.5 = 225.
        var player = PlayerWith(strength: 100);
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 50, ModifierType.Percentage)));
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 50, ModifierType.Percentage)));

        CalculatedCharacterStats result = _engine.CalculateStats(player);

        Assert.Equal(200.0, result.Attributes[AttributeType.Strength]);
    }

    [Fact]
    public void AttributeBonuses_NeverChangeTheCharactersBaseAttributes()
    {
        var player = PlayerWith(strength: 10);
        Wear(player, RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Flat)));

        _engine.CalculateStats(player);
        _engine.CalculateStats(player);   // twice: a leak would show up as 30, not 20

        Assert.Equal(10.0, player.BaseAttributes.GetValue(AttributeType.Strength));
        Assert.Equal(20.0, _engine.CalculateStats(player).Attributes[AttributeType.Strength]);
    }

    // --- Combat stat bonuses from equipment --------------------------------------------

    [Fact]
    public void FlatCombatStatBonus_IsAddedOnTopOfTheAttributePart()
    {
        var player = PlayerWith(strength: 10);
        Wear(player, RingWith(new CombatStatModifier(CombatStatTargetType.AttackDamage, 10, ModifierType.Flat)));

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(25.0, stats.AttackDamage);   // 10 x 1.5 + 10
    }

    [Fact]
    public void FlatMaxHealthBonus_IsAddedToBaseHealth()
    {
        var player = PlayerWith();   // Constitution 1
        Wear(player, RingWith(new CombatStatModifier(CombatStatTargetType.MaxHealth, 1000, ModifierType.Flat)));

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(1103.0, stats.MaxHealth);    // 1 x 3 + 100 + 1000
    }

    [Fact]
    public void PercentageMaxHealthBonus_ScalesBaseHealth_ButNotTheConstitutionPart()
    {
        // Documents the CURRENT rule: +10% applies to the 100 base, not to Constitution's 30.
        // If you decide it should scale the whole total, change this test first (expected 143).
        var player = PlayerWith(constitution: 10);
        Wear(player, RingWith(new CombatStatModifier(CombatStatTargetType.MaxHealth, 10, ModifierType.Percentage)));

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(140.0, stats.MaxHealth);     // 100 x 1.10 + 10 x 3
    }

    [Fact]
    public void ArmourAndMagicResistBonuses_AreSummedAcrossItems()
    {
        var player = PlayerWith();
        Wear(player, RingWith(new CombatStatModifier(CombatStatTargetType.Armor, 5, ModifierType.Flat)));
        Wear(player, RingWith(
            new CombatStatModifier(CombatStatTargetType.Armor, 3, ModifierType.Flat),
            new CombatStatModifier(CombatStatTargetType.MagicResistance, 4, ModifierType.Flat)));

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(8.0, stats.Armor);
        Assert.Equal(4.0, stats.MagicResistance);
    }

    // --- Only EQUIPPED items count -----------------------------------------------------

    [Fact]
    public void ItemsOnlyInTheInventory_DoNotCount()
    {
        var player = PlayerWith(strength: 10);
        var ring = RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Flat));
        player.Inventory.AddItem(ring, 1);   // carried, not worn

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(15.0, stats.AttackDamage);
    }

    [Fact]
    public void UnequippingAnItem_RemovesItsBonus()
    {
        var player = PlayerWith(strength: 10);
        var ring = RingWith(new AttributeModifier(AttributeType.Strength, 10, ModifierType.Flat));
        Wear(player, ring);

        player.Equipment.Unequip(ring);

        Assert.Equal(15.0, _engine.CalculateStats(player).CombatStats.AttackDamage);
    }

    [Fact]
    public void TwoHander_BonusesCountOnce()
    {
        var player = PlayerWith();
        var greatsword = TwoHander();
        greatsword.BonusCombatStatModifiers.Add(new CombatStatModifier(CombatStatTargetType.AttackDamage, 10, ModifierType.Flat));
        Wear(player, greatsword);

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(12.0, stats.AttackDamage);   // 1 x 1.5 + 10 (counted once) = 11.5, rounds to 12
    }

    // --- Base stats (known gap: not wired into CombatEngine yet) ------------------------

    [Fact(Skip = "CombatEngine ignores Armor.Stats - remove Skip when base armour is wired in.")]
    public void ArmourBaseStats_CountTowardsArmourAndMagicResist()
    {
        var player = PlayerWith();
        var helmet = Helmet();
        helmet.Stats = new ArmorStats(Armor: 8, MagicResist: 6);
        Wear(player, helmet);

        CombatStats stats = _engine.CalculateStats(player).CombatStats;

        Assert.Equal(8.0, stats.Armor);
        Assert.Equal(6.0, stats.MagicResistance);
    }

    [Fact(Skip = "CombatEngine ignores Armor.Stats - remove Skip when base armour is wired in.")]
    public void ArmourBaseStats_AndBonuses_StackTogether()
    {
        var player = PlayerWith();
        var helmet = Helmet();   // base Armour 5
        helmet.BonusCombatStatModifiers.Add(new CombatStatModifier(CombatStatTargetType.Armor, 3, ModifierType.Flat));
        Wear(player, helmet);

        Assert.Equal(8.0, _engine.CalculateStats(player).CombatStats.Armor);
    }

    // --- Helpers ----------------------------------------------------------------------

    /// <summary>A player whose attributes are raised from the base of 1 to the given values.</summary>
    private static Player PlayerWith(int strength = 1, int constitution = 1, int intelligence = 1)
    {
        var player = new Player();
        RaiseTo(player, AttributeType.Strength, strength);
        RaiseTo(player, AttributeType.Constitution, constitution);
        RaiseTo(player, AttributeType.Intelligence, intelligence);
        return player;
    }

    private static void RaiseTo(Player player, AttributeType attribute, int target)
    {
        while (player.BaseAttributes.GetValue(attribute) < target)
            Assert.True(player.BaseAttributes.TryIncrease(attribute), $"Couldn't raise {attribute} to {target}.");
    }

    /// <summary>Puts the item in the inventory and equips it, the same way the game does.</summary>
    private static void Wear(Humanoid humanoid, EquipmentItem item)
    {
        humanoid.Inventory.AddItem(item, 1);
        EquipResult result = humanoid.Equip(humanoid.Inventory.Items[^1]);
        Assert.True(result.Success, result.Error);
    }

    private static Accessory RingWith(params AttributeModifier[] modifiers)
    {
        var ring = Ring();
        ring.BonusAttributeModifiers.AddRange(modifiers);
        return ring;
    }

    private static Accessory RingWith(params CombatStatModifier[] modifiers)
    {
        var ring = Ring();
        ring.BonusCombatStatModifiers.AddRange(modifiers);
        return ring;
    }

    /// <summary>Character is abstract; this is the simplest non-humanoid (no inventory, no equipment).</summary>
    private sealed class TestCreature : Character { }
}