using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or ArithmeticException or IndexOutOfRangeException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    decimal tolerance = input.GetProperty("tolerance_percentage_points").GetDecimal();
    if (tolerance < 0) throw new ArgumentException("Tolerance must be nonnegative.");

    var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var results = new List<object>();
    int outsideTolerance = 0;
    foreach (var row in input.GetProperty("survey").EnumerateArray())
    {
        var name = row.GetProperty("id").GetString()?.Trim();
        decimal run = row.GetProperty("run_m").GetDecimal();
        decimal inlet = row.GetProperty("inlet_m").GetDecimal();
        decimal outlet = row.GetProperty("outlet_m").GetDecimal();
        decimal statedSlope = row.GetProperty("recorded_slope_percent").GetDecimal();
        if (string.IsNullOrEmpty(name) || !names.Add(name) || run <= 0)
            throw new ArgumentException("Each survey row needs a unique ID and positive horizontal run.");

        decimal drop = inlet - outlet;
        decimal slope = drop * 100m / run;
        decimal difference = slope - statedSlope;
        bool withinTolerance = Math.Abs(difference) <= tolerance;
        if (!withinTolerance) outsideTolerance++;
        results.Add(new
        {
            id = name, drop_m = drop, calculated_slope_percent = slope,
            difference_percentage_points = difference, within_tolerance = withinTolerance,
        });
    }
    if (results.Count == 0) throw new ArgumentException("Supply at least one survey row.");
    return new { checked_count = results.Count, outside_tolerance = outsideTolerance, survey = results };
}
