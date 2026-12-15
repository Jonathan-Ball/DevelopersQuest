using Stride.Core.Mathematics;
using Stride.Engine;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest.Scripts
{
    internal class HelloScript : SyncScript
    {
        private float _elapsed;

        public override void Start()
        {
            Log.Info("HelloScript started");
        }

        public override void Update()
        {
            _elapsed += (float)Game.UpdateTime.Elapsed.TotalSeconds;

            DebugText.Print($"Running for {_elapsed:0.0} seconds", new Int2(20, 20));
        }
    }
}
