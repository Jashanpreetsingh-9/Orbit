using System.Numerics;

static class View
{
    public static Vector3 ToScreen(Vec2 p)
    {
        var r = Math.Sqrt(p.X * p.X + p.Y * p.Y);
        if (r == 0) return Vector3.Zero;

        var scale = 2 * Math.Sqrt(r) / r;
        return new Vector3((float)(p.X * scale), 0, (float)(-p.Y * scale));
    }
}