using DevelopersQuest.Core.Characters;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace DevelopersQuest.Core.Interfaces
{
    public interface IPlayerRepository
    {
        void Save(Player player);
        Player? Load(Guid playerId);
        List<Player> LoadAll();
        bool Delete(Guid playerId);
    }
}
