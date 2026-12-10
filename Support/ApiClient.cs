using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using Reqnroll;

namespace DummyJsonApiTests.Support;

public static class Json
{
    /// <summary>camelCase property names, case-insensitive reads - matches the DummyJSON payloads.</summary>
    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}

/// <summary>A captured HTTP response: status code plus the body as raw text and parsed JSON.</summary>
public sealed class ApiResponse(HttpStatusCode statusCode, string body)
{
    public HttpStatusCode StatusCode { get; } = statusCode;
    public string Body { get; } = body;

    public JsonNode Json => JsonNode.Parse(Body)
                            ?? throw new InvalidOperationException("Response body was JSON null");

    public T As<T>() => JsonSerializer.Deserialize<T>(Body, Support.Json.Options)
                        ?? throw new InvalidOperationException($"Response body could not be read as {typeof(T).Name}");
}

/// <summary>
/// Thin wrapper over HttpClient. Step definitions only deal with relative paths,
/// request objects and <see cref="ApiResponse"/>; all HTTP plumbing lives here.
/// </summary>
public sealed class ApiClient(IReqnrollOutputHelper output)
{
    // One HttpClient for the whole run, as recommended, to avoid socket exhaustion.
    private static readonly HttpClient Http = new()
    {
        BaseAddress = new Uri(TestSettings.Current.BaseUrl),
        Timeout = TimeSpan.FromSeconds(30)
    };

    public Task<ApiResponse> GetAsync(string path, string? bearerToken = null) =>
        SendAsync(HttpMethod.Get, path, null, bearerToken);

    public Task<ApiResponse> PostAsync(string path, object body) =>
        SendAsync(HttpMethod.Post, path, body);

    public Task<ApiResponse> PutAsync(string path, object body) =>
        SendAsync(HttpMethod.Put, path, body);

    public Task<ApiResponse> DeleteAsync(string path) =>
        SendAsync(HttpMethod.Delete, path);

    private async Task<ApiResponse> SendAsync(
        HttpMethod method, string path, object? body = null, string? bearerToken = null)
    {
        using var request = new HttpRequestMessage(method, path);

        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: Json.Options);
        }

        if (bearerToken is not null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
        }

        using var response = await Http.SendAsync(request);
        var responseBody = await response.Content.ReadAsStringAsync();

        // Shows up in the test output, which makes failures much easier to diagnose.
        output.WriteLine($"{method} {path} -> {(int)response.StatusCode} {response.StatusCode}");

        return new ApiResponse(response.StatusCode, responseBody);
    }
}
