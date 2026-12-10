using System.Text.Json;

namespace DummyJsonApiTests.Support;

/// <summary>
/// Test configuration, read from appsettings.json. Each value can be overridden
/// with an environment variable (DUMMYJSON_BASEURL, DUMMYJSON_USERNAME,
/// DUMMYJSON_PASSWORD) so the suite can be pointed elsewhere in CI.
/// </summary>
public sealed record TestSettings(string BaseUrl, string Username, string Password)
{
    private static readonly Lazy<TestSettings> Instance = new(Load);

    public static TestSettings Current => Instance.Value;

    private static TestSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var fromFile = JsonSerializer.Deserialize<TestSettings>(File.ReadAllText(path), Json.Options)
                       ?? throw new InvalidOperationException($"Could not read settings from {path}");

        return new TestSettings(
            Environment.GetEnvironmentVariable("DUMMYJSON_BASEURL") ?? fromFile.BaseUrl,
            Environment.GetEnvironmentVariable("DUMMYJSON_USERNAME") ?? fromFile.Username,
            Environment.GetEnvironmentVariable("DUMMYJSON_PASSWORD") ?? fromFile.Password);
    }
}
