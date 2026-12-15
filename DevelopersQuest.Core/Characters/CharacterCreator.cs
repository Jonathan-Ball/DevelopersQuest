using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Linq;

namespace DevelopersQuest.Core.Characters
{
    public class CharacterCreator
    {
        public const int StartingBonusPoints = 20;

        public Player Player { get; init; } = new Player();

        public int AvailablePoints { get; private set; } = StartingBonusPoints;


        public bool IncreaseStat(AttributeType attribute)
        {
            if (AvailablePoints <= 0)
                return false;

            if (!Player.BaseAttributes.TryIncrease(attribute))
                return false;

            AvailablePoints--;

            return true;
        }

        public bool DecreaseStat(AttributeType attribute)
        {
            if (!Player.BaseAttributes.TryDecrease(attribute))
                return false;

            AvailablePoints++;

            return true;
        }

        public bool CanComplete()
        {
            return AvailablePoints == 0 && !string.IsNullOrWhiteSpace(Player.Name);
        }

        public Player Complete()
        {
            return Player;
        }
    }
}
