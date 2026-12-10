using DevelopersQuest.Core.Character;
using DevelopersQuest.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Infrastructure
{
    public class PlayerRepository : IPlayerRepository
    {
        // JSON file implementation
        public bool Delete(Guid playerId)
        {
            throw new NotImplementedException();
        }

        public Player? Load(Guid playerId)
        {
            throw new NotImplementedException();
        }

        public void Save(Player player)
        {
            throw new NotImplementedException();
        }
    }
}
