namespace DevelopersQuest.Desktop
{
    public readonly record struct GameTime(
    float DeltaTime,   // seconds since last frame (clamped)
    float TotalTime,   // sum of all clamped deltas = how much game time has passed
    long FrameCount);  // how many frames have run
}
