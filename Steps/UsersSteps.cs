using System.Globalization;
using DummyJsonApiTests.Models;
using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.Steps;

[Binding]
public sealed class UsersSteps(ApiClient api, ScenarioState state)
{
    private NewUser? _submittedUser;

    [When("I filter users by {string} with the value {string}")]
    public async Task WhenIFilterUsers(string key, string value)
    {
        // limit=0 asks DummyJSON for every match rather than the default first 30.
        state.Response = await api.GetAsync(
            $"users/filter?key={Uri.EscapeDataString(key)}&value={Uri.EscapeDataString(value)}&limit=0");
    }

    [Then("the number of users returned should be {int}")]
    public void ThenTheNumberOfUsersShouldBe(int expected)
    {
        var json = state.Response.Json;

        Assert.Multiple(() =>
        {
            Assert.That((int?)json["total"], Is.EqualTo(expected), "'total' attribute");
            Assert.That(json["users"]!.AsArray(), Has.Count.EqualTo(expected), "users in the payload");
        });
    }

    [Then("every user returned should have the hair colour {string}")]
    public void ThenEveryUserShouldHaveHairColour(string expected)
    {
        var colours = state.Response.Json["users"]!.AsArray()
            .Select(user => (string?)user!["hair"]!["color"]);

        Assert.That(colours, Is.All.EqualTo(expected));
    }

    [When("I add a new user with the following details")]
    public async Task WhenIAddANewUser(DataTable table)
    {
        var details = table.Rows.ToDictionary(row => row["field"], row => row["value"]);

        _submittedUser = new NewUser(
            FirstName: details["firstName"],
            LastName: details["lastName"],
            Age: int.Parse(details["age"]),
            Gender: details["gender"],
            Hair: new Hair(details["hairColour"], details["hairType"]),
            Address: new UserAddress(
                Address: details["addressLine"],
                City: details["city"],
                State: details["state"],
                StateCode: details["stateCode"],
                PostalCode: details["postalCode"],
                Coordinates: new Coordinates(
                    decimal.Parse(details["latitude"], CultureInfo.InvariantCulture),
                    decimal.Parse(details["longitude"], CultureInfo.InvariantCulture)),
                Country: details["country"]));

        state.Response = await api.PostAsync("users/add", _submittedUser);
    }

    [Then("the response should contain a generated user id")]
    public void ThenTheResponseShouldContainAGeneratedUserId()
    {
        Assert.That((int?)state.Response.Json["id"], Is.GreaterThan(0));
    }

    [Then("the user in the response should match the details I submitted")]
    public void ThenTheUserShouldMatchWhatWasSubmitted()
    {
        // Record equality compares every field, including the nested hair,
        // address and coordinates objects.
        Assert.That(state.Response.As<NewUser>(), Is.EqualTo(_submittedUser));
    }
}
