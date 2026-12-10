using System.Globalization;
using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.Steps;

[Binding]
public sealed class ProductsSteps(ApiClient api, ScenarioState state)
{
    [When("I search for products matching {string}")]
    public async Task WhenISearchForProducts(string query)
    {
        state.Response = await api.GetAsync($"products/search?q={Uri.EscapeDataString(query)}");
    }

    [Then("the product titled {string} should have a price of {decimal}")]
    public void ThenTheProductShouldHaveAPriceOf(string title, decimal expectedPrice)
    {
        // Search is a "contains" match, so pick out the exact title.
        var matches = state.Response.Json["products"]!.AsArray()
            .Where(product => (string?)product!["title"] == title)
            .ToList();

        Assert.That(matches, Has.Count.EqualTo(1), $"Expected exactly one product titled '{title}'");
        Assert.That((decimal?)matches[0]!["price"], Is.EqualTo(expectedPrice));
    }

    [When("I request product number {int} in the product list using pagination")]
    public async Task WhenIRequestProductNumber(int position)
    {
        // A page size of 1, skipping everything before the one we want.
        state.Response = await api.GetAsync($"products?limit=1&skip={position - 1}");
    }

    [Then("the response should contain exactly {int} product(s)")]
    public void ThenTheResponseShouldContainExactly(int expected)
    {
        var json = state.Response.Json;

        Assert.Multiple(() =>
        {
            Assert.That(json["products"]!.AsArray(), Has.Count.EqualTo(expected), "products in the payload");
            Assert.That((int?)json["limit"], Is.EqualTo(expected), "'limit' attribute");
        });
    }

    [Then("the only product returned should have the following details")]
    public void ThenTheOnlyProductShouldHave(DataTable table)
    {
        var expected = table.Rows[0];
        var product = state.Response.Json["products"]!.AsArray().Single()!;

        Assert.Multiple(() =>
        {
            Assert.That((int?)product["id"], Is.EqualTo(int.Parse(expected["id"])));
            Assert.That((string?)product["title"], Is.EqualTo(expected["title"]));
            Assert.That((decimal?)product["price"],
                Is.EqualTo(decimal.Parse(expected["price"], CultureInfo.InvariantCulture)));
        });
    }

    [When("I update the title of product {int} to {string}")]
    public async Task WhenIUpdateTheTitle(int productId, string newTitle)
    {
        state.Response = await api.PutAsync($"products/{productId}", new { title = newTitle });
    }

    [Then("the product in the response should have the id {int}")]
    public void ThenTheProductShouldHaveTheId(int expected)
    {
        Assert.That((int?)state.Response.Json["id"], Is.EqualTo(expected));
    }

    [Then("the product in the response should have the title {string}")]
    public void ThenTheProductShouldHaveTheTitle(string expected)
    {
        Assert.That((string?)state.Response.Json["title"], Is.EqualTo(expected));
    }
}
