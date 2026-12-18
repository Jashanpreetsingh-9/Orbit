// Units: distance = AU, time = years, mass = Suns
using Raylib_cs;
class Simulation
{
    private const double G = 4 * Math.PI * Math.PI;
    private const double Dt = 0.001; // years, 0.001 * 365 * 24 = 8.76 hrs
    private double bucket = 0.0;
    public Body Sun { get; } = new Body { Mass = 1, Position = new Vec3(0, 0, 0), Velocity = new Vec3(0, 0, 0) };
    public List<Planet> Planets { get; } = new List<Planet>
    {
            MakePlanet("Mercury", 0.39, 1.66e-7, 0.035f, 58.6f),
            MakePlanet("Venus", 0.72, 2.45e-6, 0.055f, -243f),
            MakePlanet("Earth", 1, 3.0e-6, 0.057f, 1f),
            MakePlanet("Mars", 1.52, 3.23e-7, 0.04f, 1.03f),
            MakePlanet("Jupiter", 5.2, 9.55e-4, 0.42f, 0.41f),
            MakePlanet("Saturn", 9.5, 2.86e-4, 0.35f, 0.44f),
            MakePlanet("Uranus", 19.2, 4.37e-5, 0.23f, -0.72f),
            MakePlanet("Neptune", 30, 5.15e-5, 0.22f, 0.67f)
    };

    public List<Vec3> PredictOrbit(Body body)
    {
        var ghost = new Body
        {
            Mass = body.Mass,
            Position = body.Position,
            Velocity = body.Velocity
        };
        var step = Math.Pow(body.Position.X, 1.5) / 1000;
        var points = new List<Vec3>();

        for (var i = 0; i <= 1000; i++)
        {
            points.Add(ghost.Position);
            ghost.ApplyGravity(Sun, step, G);
            ghost.Move(step);
        }
        return points;
    }
    public void Update(double years)
    {
        bucket += years;
        while (bucket >= Dt)
        {
            foreach (var planet in Planets)
            {
                planet.Body.ApplyGravity(Sun, Dt, G);
                planet.Body.Move(Dt);
            }
            bucket -= Dt;
        }
    }

    private static Planet MakePlanet(string name, double distance, double mass, float radius, float DayLength)
    {
        var body = new Body
        {
            Mass = mass,
            Position = new Vec3(distance, 0, 0),
            Velocity = new Vec3(0, 2 * Math.PI / Math.Sqrt(distance), 0)
        };
        return new Planet(name, body, radius, DayLength);
    }
}