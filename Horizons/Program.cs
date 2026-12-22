using System.ComponentModel.DataAnnotations;
using System.Globalization;
using var http = new HttpClient();

var csv = new List<string>();
string[] planets = ["Mercury", "Venus", "Earth", "Mars", "Jupiter", "Saturn", "Uranus", "Neptune"];
var sun = await FetchState(http, "10");
Console.WriteLine($"{"Sun"} {99}: {sun[0].Length} AU, {sun[1].Length} AU/year");
csv.Add($"Sun,{sun[0].X},{sun[0].Y},{sun[0].Z}, {sun[1].X},{sun[1].Y},{sun[1].Z}");
for (var i = 1; i < 9; i++)
{
    var name = planets[i - 1];
    var id = i * 100 + 99;
    var planet = await FetchState(http, $"{id}");
    Console.WriteLine($"{name} {id}: {planet[0].Length} AU, {planet[1].Length} AU/year");
    string line = $"{name},{planet[0].X},{planet[0].Y},{planet[0].Z}, {planet[1].X},{planet[1].Y},{planet[1].Z}";
    csv.Add(line);
}
File.WriteAllLines("Planets.csv", csv);

async Task<Vec3[]> FetchState(HttpClient http, string id)
{
    var url = "https://ssd.jpl.nasa.gov/api/horizons.api?format=text" +
        $"&COMMAND='{id}'" +
        "&OBJ_DATA='NO'" +
        "&EPHEM_TYPE='VECTORS'" +
        "&CENTER='500@0'" +
        "&START_TIME='2026-12-18'" +
        "&STOP_TIME='2026-12-19'" +
        "&STEP_SIZE='1d'" +
        "&OUT_UNITS='AU-D'" +
        "&REF_PLANE='ECLIPTIC'" +
        "&VEC_TABLE='2'";

    var response = await http.GetAsync(url);

    if (!response.IsSuccessStatusCode)
    {
        Console.WriteLine($"NASA said {(int)response.StatusCode}:");
    }

    var reply = await response.Content.ReadAsStringAsync();

    var lines = reply.Split('\n');

    var position = ReadVector(lines, "X =");
    var velocity = ReadVector(lines, "VX=") * 365.25;

    return [position, velocity];
}

double ReadNumber(string piece)
{
    return double.Parse(piece.Trim().Split(' ')[0], CultureInfo.InvariantCulture);
}

Vec3 ReadVector(string[] lines, string label)
{
    foreach (var line in lines)
    {
        if (!line.TrimStart().StartsWith(label)) continue;
        var parts = line.Split('=');
        var a = ReadNumber(parts[1]);
        var b = ReadNumber(parts[2]);
        var c = ReadNumber(parts[3]);

        return new Vec3(a, b, c);
    }

    throw new InvalidOperationException($"Vector '{label}' was not found in the response.");
}