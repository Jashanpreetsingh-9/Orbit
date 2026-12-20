using Raylib_cs;
using System.Numerics;
Directory.SetCurrentDirectory(AppContext.BaseDirectory);
// Units: distance = AU, time = years, mass = Suns


Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
Raylib.InitWindow(1920, 1000, "Orbit");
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

