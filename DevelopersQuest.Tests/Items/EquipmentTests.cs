using DevelopersQuest.Core.Characters;
using DevelopersQuest.Core.Items.Equipment;
using static DevelopersQuest.Tests.Items.TestItems;

namespace DevelopersQuest.Tests.Items;

public class EquipmentTests
{
    // --- One-handers and dual wielding ------------------------------------------------

    [Fact]
    public void Equip_OneHander_GoesToMainHandFirst()
    {
        var equipment = new Equipment();
        var sword = OneHander();

        EquipResult result = equipment.Equip(sword);

        Assert.True(result.Success);
        Assert.Equal(EquipmentSlot.MainHand, result.Slot);
        Assert.Same(sword, equipment.MainHand);
        Assert.Empty(result.Removed);
    }

    [Fact]
    public void Equip_SecondOneHander_GoesToOffHand()
    {
        var equipment = new Equipment();
        var longsword = OneHander("Longsword");
        var dagger = OneHander("Dagger");

        equipment.Equip(longsword);
        EquipResult result = equipment.Equip(dagger);

        Assert.Equal(EquipmentSlot.OffHand, result.Slot);
        Assert.Same(longsword, equipment.MainHand);
        Assert.Same(dagger, equipment.OffHand);
    }

    [Fact]
    public void Equip_ThirdOneHander_ReplacesMainHand()
    {
        var equipment = new Equipment();
        var first = OneHander("First");
        var second = OneHander("Second");
        var third = OneHander("Third");
        equipment.Equip(first);
        equipment.Equip(second);

        EquipResult result = equipment.Equip(third);

        Assert.Equal(EquipmentSlot.MainHand, result.Slot);
        Assert.Same(first, Assert.Single(result.Removed));
        Assert.Same(third, equipment.MainHand);
        Assert.Same(second, equipment.OffHand);
    }

    [Fact]
    public void Equip_IntoChosenOffHand_LeavesMainHandEmpty()
    {
        var equipment = new Equipment();
        var dagger = OneHander("Dagger");

        EquipResult result = equipment.Equip(dagger, EquipmentSlot.OffHand);

        Assert.True(result.Success);
        Assert.Same(dagger, equipment.OffHand);
        Assert.Null(equipment.MainHand);
    }

    // --- Two-handers -------------------------------------------------------------------

    [Fact]
    public void Equip_TwoHander_RemovesBothHandsAndBlocksOffHand()
    {
        var equipment = new Equipment();
        var longsword = OneHander("Longsword");
        var dagger = OneHander("Dagger");
        var greatsword = TwoHander();
        equipment.Equip(longsword);
        equipment.Equip(dagger);

        EquipResult result = equipment.Equip(greatsword);

        Assert.True(result.Success);
        Assert.Equal(2, result.Removed.Count);
        Assert.Contains(longsword, result.Removed);
        Assert.Contains(dagger, result.Removed);
        Assert.Same(greatsword, equipment.MainHand);
        Assert.Null(equipment.OffHand);
        Assert.True(equipment.IsOffHandBlocked);
        Assert.False(equipment.IsFree(EquipmentSlot.OffHand));
    }

    [Fact]
    public void Equip_TwoHander_CannotGoInOffHand()
    {
        var equipment = new Equipment();

        EquipResult result = equipment.Equip(TwoHander(), EquipmentSlot.OffHand);

        Assert.False(result.Success);
        Assert.Empty(equipment.EquippedItems);
    }

    [Fact]
    public void Equip_ToOffHand_WhileTwoHanderHeld_RemovesTwoHander()
    {
        var equipment = new Equipment();
        var greatsword = TwoHander();
        var dagger = OneHander("Dagger");
        equipment.Equip(greatsword);

        EquipResult result = equipment.Equip(dagger, EquipmentSlot.OffHand);

        Assert.True(result.Success);
        Assert.Same(greatsword, Assert.Single(result.Removed));
        Assert.Null(equipment.MainHand);
        Assert.Same(dagger, equipment.OffHand);
        Assert.False(equipment.IsOffHandBlocked);
    }

    [Fact]
    public void Equip_OneHanderDefault_WhileTwoHanderHeld_ReplacesTwoHander()
    {
        var equipment = new Equipment();
        var greatsword = TwoHander();
        var sword = OneHander();
        equipment.Equip(greatsword);

        EquipResult result = equipment.Equip(sword);

        Assert.Equal(EquipmentSlot.MainHand, result.Slot);
        Assert.Same(greatsword, Assert.Single(result.Removed));
        Assert.Same(sword, equipment.MainHand);
        Assert.False(equipment.IsOffHandBlocked);
    }

    [Fact]
    public void EquippedItems_TwoHander_IsListedOnlyOnce()
    {
        // Stored once in MainHand, so CombatEngine can't count its stats twice.
        var equipment = new Equipment();
        var greatsword = TwoHander();

        equipment.Equip(greatsword);

        Assert.Same(greatsword, Assert.Single(equipment.EquippedItems));
    }

    [Fact]
    public void Unequip_TwoHander_UnblocksOffHand()
    {
        var equipment = new Equipment();
        equipment.Equip(TwoHander());

        equipment.Unequip(EquipmentSlot.MainHand);

        Assert.False(equipment.IsOffHandBlocked);
        Assert.True(equipment.IsFree(EquipmentSlot.OffHand));
    }

    // --- Armour, shields, accessories --------------------------------------------------

    [Fact]
    public void Equip_Helmet_GoesToHead()
    {
        var equipment = new Equipment();
        var helmet = Helmet();

        EquipResult result = equipment.Equip(helmet);

        Assert.Equal(EquipmentSlot.Head, result.Slot);
        Assert.Same(helmet, equipment.Get(EquipmentSlot.Head));
    }

    [Fact]
    public void Equip_Helmet_InWrongSlot_FailsWithReason()
    {
        var equipment = new Equipment();

        EquipResult result = equipment.Equip(Helmet(), EquipmentSlot.Feet);

        Assert.False(result.Success);
        Assert.Null(result.Slot);
        Assert.Empty(result.Removed);
        Assert.False(string.IsNullOrWhiteSpace(result.Error));
        Assert.Empty(equipment.EquippedItems);
    }

    [Fact]
    public void Equip_Shield_OnlyGoesInOffHand()
    {
        var equipment = new Equipment();
        var shield = Shield();

        EquipResult wrongHand = equipment.Equip(shield, EquipmentSlot.MainHand);
        EquipResult automatic = equipment.Equip(shield);

        Assert.False(wrongHand.Success);
        Assert.Equal(EquipmentSlot.OffHand, automatic.Slot);
    }

    [Fact]
    public void Equip_Accessories_FillSlotOneThenTwoThenReplaceOne()
    {
        var equipment = new Equipment();
        var ring1 = Ring("Ring 1");
        var ring2 = Ring("Ring 2");
        var ring3 = Ring("Ring 3");

        EquipResult first = equipment.Equip(ring1);
        EquipResult second = equipment.Equip(ring2);
        EquipResult third = equipment.Equip(ring3);

        Assert.Equal(EquipmentSlot.Accessory1, first.Slot);
        Assert.Equal(EquipmentSlot.Accessory2, second.Slot);
        Assert.Equal(EquipmentSlot.Accessory1, third.Slot);
        Assert.Same(ring1, Assert.Single(third.Removed));
    }

    // --- Same item twice, unequipping, lookups ------------------------------------------

    [Fact]
    public void Equip_SameItemTwice_Fails()
    {
        var equipment = new Equipment();
        var sword = OneHander();
        equipment.Equip(sword, EquipmentSlot.MainHand);

        EquipResult result = equipment.Equip(sword, EquipmentSlot.OffHand);

        Assert.False(result.Success);
        Assert.Same(sword, equipment.MainHand);
        Assert.Null(equipment.OffHand);
    }

    [Fact]
    public void Unequip_Slot_ReturnsItemAndEmptiesSlot()
    {
        var equipment = new Equipment();
        var helmet = Helmet();
        equipment.Equip(helmet);

        var removed = equipment.Unequip(EquipmentSlot.Head);

        Assert.Same(helmet, removed);
        Assert.Null(equipment.Get(EquipmentSlot.Head));
    }

    [Fact]
    public void Unequip_EmptySlot_ReturnsNull()
    {
        var equipment = new Equipment();

        Assert.Null(equipment.Unequip(EquipmentSlot.Head));
    }

    [Fact]
    public void Unequip_Item_RemovesItFromWhicheverSlotItIsIn()
    {
        var equipment = new Equipment();
        var dagger = OneHander("Dagger");
        equipment.Equip(dagger, EquipmentSlot.OffHand);

        bool removed = equipment.Unequip(dagger);

        Assert.True(removed);
        Assert.Null(equipment.OffHand);
        Assert.False(equipment.IsEquipped(dagger));
    }

    [Fact]
    public void SlotOf_ReturnsTheSlot_OrNullWhenNotEquipped()
    {
        var equipment = new Equipment();
        var helmet = Helmet();
        var spare = Helmet();
        equipment.Equip(helmet);

        Assert.Equal(EquipmentSlot.Head, equipment.SlotOf(helmet));
        Assert.Null(equipment.SlotOf(spare));
    }
}

