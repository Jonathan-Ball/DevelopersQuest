using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Core.Items.Consumables
{
    public class Consumable : Item
    {
        public List<ItemEffect> Effects { get; init; } = new List<ItemEffect>();
    }
}
