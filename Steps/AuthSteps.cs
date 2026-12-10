using System.Net;
using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.Steps;

[Binding]
public sealed class AuthSteps(ApiClient api, ScenarioState state)
{
    [When("I log in with the configured credentials")]
    public async Task WhenILogIn()
    {
        var settings = TestSettings.Current;
        state.Response = await api.PostAsync("auth/login",
            new { username = settings.Username, password = settings.Password });

        // Store the token (when there is one) so later steps can call protected endpoints.
        if (state.Response.StatusCode == HttpStatusCode.OK)
        {
            state.AccessToken = (string?)state.Response.Json["accessToken"];
        }
    }

    [Given("I am authenticated with the configured credentials")]
    public async Task GivenIAmAuthenticated()
    {
        await WhenILogIn();
        Assert.That(state.AccessToken, Is.Not.Null.And.Not.Empty,
            $"Login failed during setup. Response body: {state.Response.Body}");
    }

    [When("I request the current authenticated user")]
    public async Task WhenIRequestTheCurrentUser()
    {
        state.Response = await api.GetAsync("auth/me", state.AccessToken);
    }

    [Then("the response should contain an access token")]
    public void ThenTheResponseShouldContainAnAccessToken()
    {
        var token = (string?)state.Response.Json["accessToken"];

        Assert.That(token, Is.Not.Null.And.Not.Empty);
        // A JWT is three dot-separated segments: header.payload.signature
        Assert.That(token!.Split('.'), Has.Length.EqualTo(3), "Access token is not a JWT");
    }

    [Then("the access token should be stored for later requests")]
    public void ThenTheAccessTokenShouldBeStored()
    {
        Assert.That(state.AccessToken, Is.EqualTo((string?)state.Response.Json["accessToken"]));
    }

    [Then("the authenticated user should have the following details")]
    public void ThenTheAuthenticatedUserShouldHave(DataTable table)
    {
        var expected = table.Rows[0];
        var user = state.Response.Json;

        Assert.Multiple(() =>
        {
            Assert.That((int?)user["id"], Is.EqualTo(int.Parse(expected["id"])));
            Assert.That((string?)user["firstName"], Is.EqualTo(expected["firstName"]));
            Assert.That((string?)user["lastName"], Is.EqualTo(expected["lastName"]));
        });
    }
}
