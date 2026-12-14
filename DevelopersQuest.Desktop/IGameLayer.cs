using Raylib_cs;

namespace DevelopersQuest.Desktop
{
    public interface IGameLayer : IDisposable
    {
        void Update(GameTime gameTime);
        void Render2D(GameTime gameTime);
        void Load();
    }

    public interface IGame3DLayer : IGameLayer
    {
        Camera3D Camera { get; }
        void Render3D(GameTime gameTime);
    }
}
