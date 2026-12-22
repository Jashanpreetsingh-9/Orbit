using Raylib_cs;
using System.Numerics;

class Renderer
{
    private readonly Dictionary<string, Model> models = new();
    private readonly List<List<Vector3>> orbits = new();
    private readonly List<Vector3> stars = new();
    private readonly Model sunModel;
    private readonly Model ringModel;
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

        ringModel = LoadRingModel();
        Raylib.SetMaterialShader(ref ringModel, 0, ref lighting);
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
                Raylib.DrawModelEx(
                    ringModel,
                    View.ToScreen(planet.Body.Position),
                    new Vector3(1, 0, 0),
                    27,
                    new Vector3(planet.Radius),
                    Color.White
                );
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

    private static Model LoadRingModel()
    {
        const int N = 128;
        const float inner = 1.25f, outer = 2.27f;

        var mesh = new Mesh(2 * N, 2 * N);
        mesh.AllocVertices();
        mesh.AllocTexCoords();
        mesh.AllocNormals();
        mesh.AllocIndices();

        var vertices = mesh.VerticesAs<Vector3>();
        var texcoords = mesh.TexCoordsAs<Vector2>();
        var normals = mesh.NormalsAs<Vector3>();
        var indices = mesh.IndicesAs<ushort>();

        for (var k = 0; k < N; k++)
        {
            var angle = 2 * MathF.PI * k / N;
            var next = (k + 1) % N;
            var cos = MathF.Cos(angle);
            var sin = MathF.Sin(angle);

            vertices[2 * k] = new Vector3(inner * cos, 0, inner * sin);
            vertices[2 * k + 1] = new Vector3(outer * cos, 0, outer * sin);

            texcoords[2 * k] = new Vector2(0, 0.5f);
            texcoords[2 * k + 1] = new Vector2(1, 0.5f);

            // flat ring, faces straight up
            normals[2 * k] = new Vector3(0, 1, 0);
            normals[2 * k + 1] = new Vector3(0, 1, 0);

            // slice k = 2 triangles between spoke k and spoke next
            indices[6 * k + 0] = (ushort)(2 * k);
            indices[6 * k + 1] = (ushort)(2 * next);
            indices[6 * k + 2] = (ushort)(2 * k + 1);
            indices[6 * k + 3] = (ushort)(2 * next);
            indices[6 * k + 4] = (ushort)(2 * next + 1);
            indices[6 * k + 5] = (ushort)(2 * k + 1);
        }

        Raylib.UploadMesh(ref mesh, false);
        var model = Raylib.LoadModelFromMesh(mesh);
        var texture = Raylib.LoadTexture("textures/saturn_ring.png");
        Raylib.SetMaterialTexture(ref model, 0, MaterialMapIndex.Albedo, ref texture);
        return model;
    }
}