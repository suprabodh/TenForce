using System.Net;
using System.Reflection;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.DataTransferObjects;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services;
using Test_Taste_Console_Application.Utilities;

var tests = typeof(Tests).GetMethods(BindingFlags.Public | BindingFlags.Static);
var failed = 0;
var realOut = Console.Out;

foreach (var test in tests)
{
    try
    {
        test.Invoke(null, null);
        Console.SetOut(realOut);
        Console.WriteLine($"PASS  {test.Name}");
    }
    catch (Exception exception)
    {
        Console.SetOut(realOut);
        failed++;
        var inner = exception is TargetInvocationException { InnerException: { } innerException } ? innerException : exception;
        Console.WriteLine($"FAIL  {test.Name}: {inner.Message}");
    }
}

Console.WriteLine();
Console.WriteLine($"{tests.Length - failed}/{tests.Length} passed");
return failed == 0 ? 0 : 1;

public static class Tests
{
    public static void Moon_with_zero_kelvin_has_unknown_temperature()
    {
        Assert.True(new Moon(new MoonDto { Id = "carme", AvgTemp = 0 }).AverageTemperature == null, "0 K must be unknown");
        Assert.Equal(110f, new Moon(new MoonDto { Id = "io", AvgTemp = 110 }).AverageTemperature);
    }

    public static void Planet_average_moon_temperature_ignores_unknown_temperatures()
    {
        var planet = new Planet(new PlanetDto { Id = "jupiter" }, new[]
        {
            new Moon(new MoonDto { Id = "io", AvgTemp = 110 }),
            new Moon(new MoonDto { Id = "europe", AvgTemp = 102 }),
            new Moon(new MoonDto { Id = "carme", AvgTemp = 0 })
        });

        Assert.Equal(106f, planet.AverageMoonTemperature);
        Assert.Equal(2, planet.TotalMoonsWithKnownTemperature);
    }

    public static void Planet_average_moon_temperature_is_null_without_data()
    {
        var withoutMoons = new Planet(new PlanetDto { Id = "mercure" }, Array.Empty<Moon>());
        var withUnknownMoons = new Planet(new PlanetDto { Id = "neptune" }, new[] { new Moon(new MoonDto { Id = "psamathee" }) });

        Assert.True(withoutMoons.AverageMoonTemperature == null, "no moons must give null");
        Assert.True(withUnknownMoons.AverageMoonTemperature == null, "only unknown temperatures must give null");
    }

    public static void Temperature_is_formatted_in_kelvin_and_celsius()
    {
        Assert.Equal("250.00", TemperatureConverter.FormatKelvin(250f));
        Assert.Equal("-23.15", TemperatureConverter.FormatCelsius(250f));
        Assert.Equal(OutputString.NoTemperatureData, TemperatureConverter.FormatKelvin(null));
    }

    public static void Every_request_carries_the_bearer_api_key()
    {
        var api = new FakeApi();
        var services = api.CreateServices();

        services.Planets.GetAllPlanets();

        Assert.True(api.Requests.Count > 0, "no requests sent");
        Assert.True(api.Requests.All(request => request.Headers.Authorization?.Scheme == "Bearer"
                                                && request.Headers.Authorization.Parameter == FakeApi.Key), "missing Bearer key");
    }

    public static void Planets_are_linked_to_moons_with_few_requests_and_cached()
    {
        var api = new FakeApi();
        var services = api.CreateServices();

        var planets = services.Planets.GetAllPlanets().ToList();
        services.Planets.GetAllPlanets();
        services.Moons.GetAllMoons();

        var earth = planets.Single(planet => planet.Id == "terre");
        var jupiter = planets.Single(planet => planet.Id == "jupiter");

        Assert.Equal(3, planets.Count);
        Assert.Equal("lune", earth.Moons.Single().Id);
        Assert.Equal(3, jupiter.Moons.Count);
        Assert.Equal(106f, jupiter.AverageMoonTemperature);
        Assert.Equal(3, api.Requests.Count);
    }

    public static void Bodies_that_are_not_moons_are_left_out_of_the_moon_list()
    {
        var services = new FakeApi().CreateServices();

        Assert.True(services.Moons.GetAllMoons().All(moon => moon.Id != "pluton"), "Pluto is not a moon");
    }

    public static void Rejected_api_key_gives_a_clear_error()
    {
        var services = new FakeApi { StatusCode = HttpStatusCode.Unauthorized }.CreateServices();

        var exception = Assert.Throws<HttpRequestException>(() => services.Planets.GetAllPlanets());
        Assert.True(exception.Message.Contains("401"), exception.Message);
    }

    public static void Temperature_output_lists_only_planets_with_moons()
    {
        var services = new FakeApi().CreateServices();
        var output = new StringWriter();
        Console.SetOut(output);

        new ScreenOutputService(services.Planets, services.Moons).OutputAllPlanetsAndTheirAverageMoonTemperatureToConsole();

        var lines = output.ToString().Split(Environment.NewLine);
        Assert.True(lines.Any(line => line.StartsWith("Jupiter") && line.Contains("106.00") && line.Contains("2 of 3")), "Jupiter row wrong");
        Assert.True(lines.Any(line => line.StartsWith("Terre") && line.Contains("250.00")), "Earth row wrong");
        Assert.True(!lines.Any(line => line.StartsWith("Mercure")), "Mercury has no moons");
    }

    public static void File_output_writes_three_csv_files()
    {
        var services = new FakeApi().CreateServices();
        var folder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Console.SetOut(new StringWriter());

        var fileOutput = new FileOutputService(services.Planets, services.Moons, folder);
        fileOutput.OutputAllPlanetsAndTheirAverageMoonTemperatureToFile();
        fileOutput.OutputAllMoonsAndTheirMassToFile();
        fileOutput.OutputAllPlanetsAndTheirMoonsToFile();

        var temperatures = File.ReadAllLines(Path.Combine(folder, PathName.AllPlanetsAndTheirAverageMoonTemperatureFile));
        Assert.Equal(3, temperatures.Length);
        Assert.True(temperatures.Contains("jupiter,106.00,-167.15,2,3"), string.Join(" | ", temperatures));
        Assert.True(File.Exists(Path.Combine(folder, PathName.AllMoonsAndTheirMassFile)), "mass file missing");
        Assert.True(File.Exists(Path.Combine(folder, PathName.AllPlanetsAndTheirMoonsFile)), "planets file missing");
    }

    public static void Api_key_is_read_from_environment_then_local_settings()
    {
        var folder = Directory.CreateTempSubdirectory().FullName;

        Assert.Equal("env-key", new ApiKeyProvider(_ => " env-key ", folder).GetApiKey());
        Assert.Throws<InvalidOperationException>(() => new ApiKeyProvider(_ => null!, folder).GetApiKey());

        File.WriteAllText(Path.Combine(folder, ConfigurationFileName.LocalSettings), "{ \"SolarSystemApiKey\": \"file-key\" }");
        Assert.Equal("file-key", new ApiKeyProvider(_ => null!, folder).GetApiKey());
    }
}

public sealed class FakeApi : HttpMessageHandler
{
    public const string Key = "test-key";

    private const string Planets = """
        {"bodies":[
          {"id":"mercure","semimajorAxis":57909227,"moons":null},
          {"id":"terre","semimajorAxis":149598023,"moons":[{"moon":"La Lune","rel":"https://api.le-systeme-solaire.net/rest/bodies/lune"}]},
          {"id":"jupiter","semimajorAxis":778340821,"moons":[
            {"moon":"Io","rel":"https://api.le-systeme-solaire.net/rest/bodies/io"},
            {"moon":"Europe","rel":"https://api.le-systeme-solaire.net/rest/bodies/europe"},
            {"moon":"Carme","rel":"https://api.le-systeme-solaire.net/rest/bodies/carme"}]}
        ]}
        """;

    private const string Moons = """
        {"bodies":[
          {"id":"lune","bodyType":"Moon","mass":{"massValue":7.346,"massExponent":22},"avgTemp":250},
          {"id":"io","bodyType":"Moon","mass":{"massValue":8.93,"massExponent":22},"avgTemp":110},
          {"id":"carme","bodyType":"Moon","mass":{"massValue":1.3,"massExponent":17},"avgTemp":0},
          {"id":"pluton","bodyType":"Dwarf Planet","mass":{"massValue":1.303,"massExponent":22},"avgTemp":37}
        ]}
        """;

    private const string Europa = """
        {"id":"europe","bodyType":"Moon","mass":{"massValue":4.8,"massExponent":22},"avgTemp":102}
        """;

    public HttpStatusCode StatusCode { get; init; } = HttpStatusCode.OK;

    public List<HttpRequestMessage> Requests { get; } = new();

    public (PlanetService Planets, MoonService Moons) CreateServices()
    {
        var httpClientService = new HttpClientService(new HttpClient(this), new ApiKeyProvider(_ => Key, Path.GetTempPath()));
        var moons = new MoonService(httpClientService);
        return (new PlanetService(httpClientService, moons), moons);
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);
        var pathAndQuery = Uri.UnescapeDataString(request.RequestUri!.PathAndQuery);

        string body;
        if (pathAndQuery == UriPath.GetAllPlanetsWithMoonsQueryParameters) body = Planets;
        else if (pathAndQuery == UriPath.GetAllMoonsWithMassQueryParameters) body = Moons;
        else if (pathAndQuery == UriPath.GetMoonByIdQueryParameters + "europe") body = Europa;
        else return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));

        return Task.FromResult(new HttpResponseMessage(StatusCode) { Content = new StringContent(body) });
    }
}

public static class Assert
{
    public static void True(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    public static void Equal<T>(T expected, T actual)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"expected <{expected}> but was <{actual}>");
    }

    public static TException Throws<TException>(Action action) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException exception)
        {
            return exception;
        }

        throw new Exception($"expected {typeof(TException).Name}");
    }
}
