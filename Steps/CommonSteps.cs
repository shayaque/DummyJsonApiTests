using DummyJsonApiTests.Support;
using NUnit.Framework;
using Reqnroll;

namespace DummyJsonApiTests.Steps;

[Binding]
public sealed class CommonSteps(ScenarioState state)
{
    [Then("the response status code should be {int}")]
    public void ThenTheResponseStatusCodeShouldBe(int expected)
    {
        Assert.That((int)state.Response.StatusCode, Is.EqualTo(expected),
            $"Unexpected status code. Response body: {state.Response.Body}");
    }
}
