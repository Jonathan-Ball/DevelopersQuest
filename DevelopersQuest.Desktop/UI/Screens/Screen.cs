namespace DevelopersQuest.Desktop.UI.Screens
{
    public abstract class Screen
    {
        public virtual bool IsOverlay { get; }
        public abstract void Update(GameTime gameTime, MouseInputSnapshot mouseInput);
        public abstract void Render();
        public virtual void OnEnter() { }
        public virtual void OnExit() { }
        public virtual void OnPause() { }
        public virtual void OnResume() { }
    }
}
