using System.Numerics;

static class View
{
    public static Vector3 ToScreen(Vec3 p)
    {
        var r = Math.Sqrt(p.X * p.X + p.Y * p.Y + p.Z * p.Z);
        if (r == 0) return Vector3.Zero;

        var scale = 2 * Math.Sqrt(r) / r;
        return new Vector3((float)(p.X * scale), (float)(p.Z * scale), (float)(-p.Y * scale));
    }
}