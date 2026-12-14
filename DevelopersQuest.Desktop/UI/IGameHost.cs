namespace DevelopersQuest.Desktop.UI
{
    /// <summary>
    /// What layers and screens are allowed to ask of the game itself.
    /// GameLoop implements this; everything else only sees this small interface.
    /// </summary>
    public interface IGameHost
    {
        void RequestQuit();
    }
}
