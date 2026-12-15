using Stride.Engine;
using System;
using System.Collections.Generic;
using System.Text;

namespace DevelopersQuest
{
    public class DisplaySettings : StartupScript
    {
        public bool IsFullscreen { get; set; } = false;
        public int PreferredBackBufferWidth { get; set; } = 1920;
        public int PreferredBackBufferHeight { get; set; } = 1080;
        public override void Start()
        {
            base.Start();

            var graphics = ((Game)Game).GraphicsDeviceManager;
            graphics.PreferredBackBufferWidth = PreferredBackBufferWidth;
            graphics.PreferredBackBufferHeight = PreferredBackBufferHeight;
            graphics.IsFullScreen = IsFullscreen;
            graphics.ApplyChanges();
        }
    }
}
