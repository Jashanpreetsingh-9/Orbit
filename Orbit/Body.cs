class Body
{
    public double Mass { get; set; }
    public Vec3 Velocity { get; set; }
    public Vec3 Position { get; set; }

    public void Move(double dt)
    {
        Position += Velocity * dt;
    }

    public void ApplyGravity(Body Source, double dt, double G)
    {

        var toSource = Source.Position - Position;
        var distance = toSource.Length;
        if (distance != 0)
        {
            var pull = G * Source.Mass / (distance * distance);
            Velocity += toSource * (pull / distance) * dt;
        }
    }
}

