using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.Steps;

[Binding]
public sealed class CartsSteps(ApiClient api, ScenarioState state)
{
    [When("I add the following products to a new cart for user {int}")]
    public async Task WhenIAddProductsToANewCart(int userId, DataTable table)
    {
        var products = table.Rows
            .Select(row => new { id = int.Parse(row["productId"]), quantity = int.Parse(row["quantity"]) })
            .ToList();

        state.Response = await api.PostAsync("carts/add", new { userId, products });
    }

    [Then("the cart should contain {int} products")]
    public void ThenTheCartShouldContain(int expected)
    {
        var json = state.Response.Json;

        Assert.Multiple(() =>
        {
            Assert.That(json["products"]!.AsArray(), Has.Count.EqualTo(expected), "products in the payload");
            Assert.That((int?)json["totalProducts"], Is.EqualTo(expected), "'totalProducts' attribute");
        });
    }

    [Then("the total discount percentage across the cart products should be {decimal}")]
    public void ThenTheTotalDiscountPercentageShouldBe(decimal expected)
    {
        // decimal, not double, so the sum is exact and needs no tolerance.
        var total = state.Response.Json["products"]!.AsArray()
            .Sum(product => (decimal)product!["discountPercentage"]!);

        Assert.That(total, Is.EqualTo(expected));
    }

    [When("I delete cart {int}")]
    public async Task WhenIDeleteCart(int cartId)
    {
        state.Response = await api.DeleteAsync($"carts/{cartId}");
    }

    [Then("the cart in the response should have the id {int}")]
    public void ThenTheCartShouldHaveTheId(int expected)
    {
        Assert.That((int?)state.Response.Json["id"], Is.EqualTo(expected));
    }

    [Then("the cart should be marked as deleted")]
    public void ThenTheCartShouldBeMarkedAsDeleted()
    {
        var json = state.Response.Json;

        Assert.Multiple(() =>
        {
            Assert.That((bool?)json["isDeleted"], Is.True, "'isDeleted' attribute");
            Assert.That(DateTimeOffset.TryParse((string?)json["deletedOn"], out _), Is.True,
                "'deletedOn' should be a valid timestamp");
        });
    }
}
