using Raylib_cs;
using System.Numerics;

class Renderer
{
    private readonly Dictionary<string, Model> models = new();
    private readonly List<List<Vector3>> orbits = new();
    private readonly List<Vector3> stars = new();
    private readonly Model sunModel;
    private float spin = 0f;

    public Renderer(Simulation simulation)
    {

        foreach (var planet in simulation.Planets)
        {
            orbits.Add(simulation.PredictOrbit(planet.Body).Select(View.ToScreen).ToList());
        }
        var lighting = Raylib.LoadShader("shaders/light.vs", "shaders/light.fs");
        foreach (var planet in simulation.Planets)
        {
            var model = LoadPlanetModel(planet.Name);
            Raylib.SetMaterialShader(ref model, 0, ref lighting);
            models[planet.Name] = model;
        }
        sunModel = LoadPlanetModel("Sun");
        var random = new Random(42);
        for (var i = 0; i < 1500; i++)
        {
            var direction = new Vector3(
                random.NextSingle() - 0.5f,
                random.NextSingle() - 0.5f,
                random.NextSingle() - 0.5f
            );
            stars.Add(Vector3.Normalize(direction) * 500);
        }
    }

    public void Draw(Simulation simulation, Camera3D camera)
    {
        spin += Raylib.GetFrameTime() * 100;
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.BeginMode3D(camera);
        foreach (var star in stars)
        {
            Raylib.DrawCube(star, 1, 1, 1, Color.White);
        }
        foreach (var orbit in orbits)
        {
            for (var i = 0; i < orbit.Count - 1; i++)
            {
                Raylib.DrawLine3D(orbit[i], orbit[i + 1], Color.DarkGray);
            }
        }

        Raylib.DrawModelEx(
                sunModel,
                View.ToScreen(simulation.Sun.Position),
                new Vector3(0, 1, 0), spin / 25,
                new Vector3(0.75f),
                Color.White
            );

        foreach (var planet in simulation.Planets)
        {
            Raylib.DrawModelEx(
                models[planet.Name],
                View.ToScreen(planet.Body.Position),
                new Vector3(0, 1, 0), spin / planet.DayLength,
                new Vector3(planet.Radius),
                Color.White
            );
            if (planet.Name == "Saturn")
            {
                var ringColor = Raylib.Fade(new Color(220, 200, 155, 255), 0.5f);
                for (var r = 1.25f; r < 2.27f; r += 0.01f)
                {
                    Raylib.DrawCircle3D(
                        View.ToScreen(planet.Body.Position),
                        planet.Radius * r,
                        new Vector3(1, 0, 0), 90 - 27,
                        ringColor
                    );
                }
            }
        }
        Raylib.EndMode3D();
        Raylib.EndDrawing();
    }

    private static Model LoadPlanetModel(string name)
    {
        var image = Raylib.LoadImage($"textures/{name.ToLower()}.png");

        Raylib.ImageRotateCCW(ref image);
        Raylib.ImageFlipVertical(ref image);

        var texture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);

        var model = Raylib.LoadModelFromMesh(Raylib.GenMeshSphere(1, 32, 32));
        Raylib.SetMaterialTexture(ref model, 0, MaterialMapIndex.Albedo, ref texture);

        model.Transform = Raymath.MatrixRotateX(-90 * Raylib.DEG2RAD);
        return model;
    }
}