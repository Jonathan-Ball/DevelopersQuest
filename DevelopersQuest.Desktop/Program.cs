using DevelopersQuest.Desktop;
using DevelopersQuest.Desktop.Scenes;
using DevelopersQuest.Desktop.UI;
using R3D_cs;

var settings = new GameLoopSettings(
    WindowTitle: "DevelopersQuest",
    WindowSize: new WindowSize(1280, 720),
    TargetFps: 60,
    IsBorderless: false,
    AntiAliasingMode: AntiAliasingMode.Fxaa);

var game = new GameLoop(settings);

game.AddLayer(new HallSceneLayer());

game.AddLayer(new UiLayer(game));

game.Run();