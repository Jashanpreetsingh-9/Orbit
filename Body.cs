class Body
{
    public double Mass { get; set; }
    public Vec2 Velocity { get; set; }
    public Vec2 Position { get; set; }

    public void Move(double dt)
    {
        Position = new Vec2(
        Position.X + Velocity.X * dt,
        Position.Y + Velocity.Y * dt
        );
    }

    public void ApplyGravity(Body Source, double dt, double G)
    {
        var dx = Source.Position.X - Position.X;
        var dy = Source.Position.Y - Position.Y;
        var distance = Math.Sqrt(dx * dx + dy * dy);

        var pull = G * Source.Mass / (distance * distance);
        var ax = pull * dx / distance;
        var ay = pull * dy / distance;

        Velocity = new Vec2(
            Velocity.X + ax * dt,
            Velocity.Y + ay * dt
        );

    }
}

