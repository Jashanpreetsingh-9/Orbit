// Units: distance = AU, time = years, mass = Suns
using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(1800, 950, "Orbit");
Raylib.SetTargetFPS(120);

var camera = new Camera3D
{
    Position = new Vector3(0, 8, 14),
    Target = new Vector3(0, 0, 0),
    Up = new Vector3(0, 1, 0),
    FovY = 45,
    Projection = CameraProjection.Perspective
};

var simulation = new Simulation();
var orbits = new List<List<Vector3>>();

foreach (var planet in simulation.Planets)
{
    orbits.Add(simulation.PredictOrbit(planet.Body).Select(ToScreen).ToList());
}
var angle = 0f;
var distance = 14f;
var height = 0.5f;

var image = Raylib.LoadImage("textures/earth.png");
Raylib.ImageRotateCCW(ref image);
Raylib.ImageFlipVertical(ref image);

var earthTexture = Raylib.LoadTextureFromImage(image);
Raylib.UnloadImage(image);

var earthModel = Raylib.LoadModelFromMesh(Raylib.GenMeshSphere(1, 32, 32));
Raylib.SetMaterialTexture(ref earthModel, 0, MaterialMapIndex.Albedo, ref earthTexture);

while (!Raylib.WindowShouldClose())
{
    simulation.Update(Raylib.GetFrameTime() * 0.1);
    // 3. Draw one frame
    if (Raylib.IsMouseButtonDown(MouseButton.Left))
    {
        angle -= Raylib.GetMouseDelta().X * 0.005f;
        height += Raylib.GetMouseDelta().Y * 0.003f;
    }


    distance = Math.Clamp(distance - Raylib.GetMouseWheelMove(), 3f, 60f);
    height = Math.Clamp(height, 0.1f, 3f);
    camera.Position = new Vector3(
        MathF.Sin(angle) * distance,
        distance * height,
        MathF.Cos(angle) * distance
    );

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.Black);
    Raylib.BeginMode3D(camera);
    foreach (var orbit in orbits)
    {
        for (var i = 0; i < orbit.Count - 1; i++)
        {
            Raylib.DrawLine3D(orbit[i], orbit[i + 1], Color.DarkGray);
        }
    }
    Raylib.DrawSphere(new Vector3(0, 0, 0), 0.75f, Color.Yellow);
    foreach (var planet in simulation.Planets)
    {
        if (planet.Name == "Earth")
        {
            Raylib.DrawModelEx(
                earthModel,
                ToScreen(planet.Body.Position),
                new Vector3(1, 0, 0), -90,
                new Vector3(planet.Radius),
                Color.White
            );
        }
        else
        {
            Raylib.DrawSphere(ToScreen(planet.Body.Position), planet.Radius, planet.Color);
        }

    }
    Raylib.EndMode3D();
    Raylib.EndDrawing();
}

Raylib.CloseWindow();



Vector3 ToScreen(Vec2 p)
{
    var r = Math.Sqrt(p.X * p.X + p.Y * p.Y);
    if (r == 0) return Vector3.Zero;

    var scale = 2 * Math.Sqrt(r) / r;
    return new Vector3((float)(p.X * scale), 0, (float)(-p.Y * scale));
}


