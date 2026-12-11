using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Core.Items.Consumables
{
    public class Consumable : Item
    {
    }

    public class HealthPotion : Consumable
    {
        public double HealthRestored { get; set; }
    }
    public class ManaPotion : Consumable
    {
        public double ManaRestored { get; set; }
    }
    public class PoisonResistancePotion : Consumable
    {
        public double PoisonResistance { get; set; }
    }
}
