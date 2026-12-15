using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace DevelopersQuest.Core.Characters
{
    public class Player : Humanoid
    {
        [JsonInclude]
        public int Experience { get; private set; }
    }
}
