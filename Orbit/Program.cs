using Raylib_cs;
using System.Numerics;
Directory.SetCurrentDirectory(AppContext.BaseDirectory);
// Units: distance = AU, time = years, mass = Suns


Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint | ConfigFlags.ResizableWindow);
Raylib.InitWindow(1280, 720, "Orbit");

var monitor = Raylib.GetCurrentMonitor();
Raylib.SetWindowSize(
    (int)(Raylib.GetMonitorWidth(monitor) * 0.85),
    (int)(Raylib.GetMonitorHeight(monitor) * 0.85)
);
Raylib.SetWindowPosition(
    (int)(Raylib.GetMonitorWidth(monitor) * 0.075),
    (int)(Raylib.GetMonitorHeight(monitor) * 0.075)
);

Raylib.SetTargetFPS(120);

var simulation = new Simulation();
var renderer = new Renderer(simulation);
var flyCamera = new FlyCamera();

while (!Raylib.WindowShouldClose())
{
    simulation.Update(Raylib.GetFrameTime() * 0.1);
    flyCamera.Update(simulation);
    renderer.Draw(simulation, flyCamera.Camera);
}

Raylib.CloseWindow();

