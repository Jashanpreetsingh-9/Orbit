using Raylib_cs;
using System.Numerics;

class FlyCamera
{
    private Camera3D camera = new Camera3D
    {
        Up = new Vector3(0, 1, 0),
        FovY = 45,
        Projection = CameraProjection.Perspective
    };
    private float angle = 0f;
    private float distance = 14f;
    private float height = 0.5f;
    private int focus = -1;          // -1 means the Sun

    public Camera3D Camera => camera;

    public void Update(Simulation simulation)
    {
        // 1. Drag to look around
        if (Raylib.IsMouseButtonDown(MouseButton.Left))
        {
            angle -= Raylib.GetMouseDelta().X * 0.005f;
            height += Raylib.GetMouseDelta().Y * 0.003f;
        }

        // 2. Pick a planet: 0 = Sun, 1 to 8 = Mercury to Neptune
        if (Raylib.IsKeyPressed(KeyboardKey.Zero)) focus = -1;
        for (var i = 0; i < simulation.Planets.Count; i++)
        {
            if (Raylib.IsKeyPressed(KeyboardKey.One + i)) focus = i;
        }

        // 3. Where is it, and how big?
        var target = Vector3.Zero;
        var radius = 0.75f;
        if (focus >= 0)
        {
            var planet = simulation.Planets[focus];
            target = View.ToScreen(planet.Body.Position);
            radius = planet.Radius;
        }

        // 4. Zoom, without flying inside it
        distance = Math.Clamp(distance * (1 - Raylib.GetMouseWheelMove() * 0.1f), radius * 3, 60f);
        height = Math.Clamp(height, 0.1f, 3f);

        // 5. Circle around the target
        camera.Target = target;
        camera.Position = target + new Vector3(
            MathF.Sin(angle) * distance,
            distance * height,
            MathF.Cos(angle) * distance
        );
    }
}