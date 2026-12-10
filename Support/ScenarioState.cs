namespace DummyJsonApiTests.Support;

/// <summary>
/// Per-scenario state shared between step definition classes. Reqnroll creates
/// one instance per scenario and injects it, so scenarios stay independent.
/// </summary>
public sealed class ScenarioState
{
    private ApiResponse? _response;

    /// <summary>The most recent API response in this scenario.</summary>
    public ApiResponse Response
    {
        get => _response ?? throw new InvalidOperationException("No request has been sent in this scenario yet.");
        set => _response = value;
    }

    /// <summary>Access token captured from a successful login.</summary>
    public string? AccessToken { get; set; }
}
