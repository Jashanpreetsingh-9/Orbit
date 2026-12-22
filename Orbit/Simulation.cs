// Units: distance = AU, time = years, mass = Suns
using System.Globalization;
class Simulation
{
    private static double Num(string text) => double.Parse(text, CultureInfo.InvariantCulture);
    private const double G = 4 * Math.PI * Math.PI;
    private const double Dt = 0.001; // years, 0.001 * 365 * 24 = 8.76 hrs
    private double bucket = 0.0;
    public Body Sun { get; } = new Body { Mass = 1, Position = new Vec3(0, 0, 0), Velocity = new Vec3(0, 0, 0) }; // position and velocity come from Planets.csv

    Dictionary<string, (double Mass, float Radius, float DayLength)> info = new()
    {

        ["Mercury"] = (1.66e-7, 0.035f, 58.6f),
        ["Venus"] = (2.45e-6, 0.055f, -243f),
        ["Earth"] = (3.0e-6, 0.057f, 1f),
        ["Mars"] = (3.23e-7, 0.04f, 1.03f),
        ["Jupiter"] = (9.55e-4, 0.42f, 0.41f),
        ["Saturn"] = (2.86e-4, 0.35f, 0.44f),
        ["Uranus"] = (4.37e-5, 0.23f, -0.72f),
        ["Neptune"] = (5.15e-5, 0.22f, 0.67f),
    };

    private readonly List<Body> bodies = new();


    public List<Planet> Planets { get; } = new();

    public Simulation()
    {
        foreach (var line in File.ReadAllLines("Planets.csv"))
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            var parts = line.Split(',');
            var name = parts[0];
            var position = new Vec3(Num(parts[1]), Num(parts[2]), Num(parts[3]));
            var velocity = new Vec3(Num(parts[4]), Num(parts[5]), Num(parts[6]));

            if (name == "Sun")
            {
                Sun.Position = position;
                Sun.Velocity = velocity;
                continue;
            }
            var (mass, radius, dayLength) = info[name];
            Planets.Add(MakePlanet(name, mass, position, velocity, radius, dayLength));
        }

        bodies.Add(Sun);
        foreach (var planet in Planets)
        {
            bodies.Add(planet.Body);
        }
    }
    public List<Vec3> PredictOrbit(Body body)
    {
        var r = (body.Position - Sun.Position).Length;
        var v = body.Velocity.Length;
        var a = 1 / (2 / r - v * v / G);
        var ghost = new Body
        {
            Mass = body.Mass,
            Position = body.Position,
            Velocity = body.Velocity
        };

        var step = Math.Pow(a, 1.5) / 1000;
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
            foreach (var body in bodies)
            {
                foreach (var puller in bodies)
                {
                    if (puller == body)
                    {
                        continue;
                    }
                    body.ApplyGravity(puller, Dt, G);

                }

            }
            foreach (var body in bodies)
            {
                body.Move(Dt);
            }
            bucket -= Dt;
        }
    }

    private static Planet MakePlanet(string name, double mass, Vec3 position, Vec3 velocity, float radius, float DayLength)
    {
        var body = new Body
        {
            Mass = mass,
            Position = position,
            Velocity = velocity
        };
        return new Planet(name, body, radius, DayLength);
    }
}