# DummyJSON API Test Automation

API tests for [DummyJSON](https://dummyjson.com), written in C# with Gherkin scenarios. The suite covers the nine exercises in the STA API Coding Challenge across the Auth, Users, Products and Cart resources.

## Tech stack

| Concern | Choice |
| --- | --- |
| Language / runtime | C# on .NET 10 (LTS) |
| BDD / Gherkin | [Reqnroll](https://reqnroll.net) 3.x |
| Test runner | NUnit 5 |
| HTTP client | `System.Net.Http.HttpClient` + `System.Text.Json` |

## Running the tests

Prerequisite: the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet test
```

Settings are read from `appsettings.json`. You can override each one with an environment variable: `DUMMYJSON_BASEURL`, `DUMMYJSON_USERNAME` or `DUMMYJSON_PASSWORD`.

## Project structure

```
Features/   Gherkin feature files: Auth, Users, Products, Carts
Steps/      Step definitions, one class per resource, plus CommonSteps for shared steps
Support/    ApiClient (HTTP wrapper), ScenarioState (per-scenario state), TestSettings
Models/     Request model for the "add user" scenario
```

## Scenarios and endpoints

| # | Exercise | Endpoint | What is checked |
| --- | --- | --- | --- |
| 1 | Authenticate and store the token | `POST /auth/login` | 200; the response has a JWT access token; the token is stored |
| 2 | Current authenticated user | `GET /auth/me` (Bearer token) | 200; id = 1, firstName = Emily, lastName = Johnson |
| 3 | Users with red hair | `GET /users/filter?key=hair.color&value=Red&limit=0` | 200; `total` and the array length are both 25; every user's hair colour is Red |
| 4 | Add a new user | `POST /users/add` | 201; a generated id; the echoed user matches the request (name, age, gender, hair, full address with coordinates) |
| 5 | Price of iPhone 13 Pro | `GET /products/search?q=iPhone 13 Pro` | 200; the product with that exact title costs 1099.99 |
| 6 | 15th product via pagination | `GET /products?limit=1&skip=14` | 200; exactly one product; id 15, title, price 799.99 |
| 7 | Update the title of product 121 | `PUT /products/121` | 200; id 121; the title is updated |
| 8 | Add 5 products to a cart | `POST /carts/add` | 201; 5 products; the sum of each product's `discountPercentage` is 62.11 |
| 9 | Delete a cart | `DELETE /carts/1` | 200; id 1; `isDeleted` is true; `deletedOn` is a valid timestamp |

## Development decisions

- **Reqnroll rather than SpecFlow.** SpecFlow is end-of-life. Reqnroll is its maintained, open-source successor and uses the same Gherkin and binding model.
- **Plain `HttpClient`.** The challenge only needs simple JSON-over-REST calls, so a third-party client such as RestSharp adds little. One static `HttpClient` is shared across the run, as Microsoft recommends, to avoid socket exhaustion.
- **A thin API client layer.** Step definitions call `ApiClient` with relative paths and never touch the HTTP plumbing. Every request and its status code is written to the test output, which makes failures easier to diagnose.
- **Per-scenario state through dependency injection.** Reqnroll's built-in container gives each scenario its own `ScenarioState` (the last response and the access token). This lets several step classes share data without static state, and keeps scenarios independent.
- **Each scenario stands alone.** Scenario 2 logs in through its own `Given` step instead of relying on scenario 1 having run first. Tests can therefore run in any order, or on their own.
- **Built around DummyJSON being stateless.** Write operations are simulated, so no scenario reads data back after a write. Each one validates the status code and payload of the write response. For example, the cart scenario checks `isDeleted`/`deletedOn` rather than expecting a later GET to return 404.
- **Test data stays in the Gherkin.** Expected values (ids, names, prices, the red-hair count) and request data (the new user, cart products) are in the feature files, where a non-developer can read and change them.
- **Search results are matched exactly.** Product search is a "contains" match, so the price check selects the product whose title is exactly "iPhone 13 Pro" rather than taking the first result.
- **Pagination uses `limit=1&skip=14`.** This returns a page containing only the 15th product. The test asserts that the `products` array has exactly one item and that `limit` is 1.
- **The total discount percentage is summed per product.** The exercise asks for a percentage, not the `discountedTotal` price. The test sums each product's `discountPercentage`, using `decimal` so the comparison is exact and needs no floating-point tolerance.
- **Records for request payloads.** `NewUser` and its nested types are C# records. Because records compare by value, the submitted and echoed user can be compared in a single assertion that covers every nested address field.
- **`Assert.Multiple`** is used wherever several attributes are checked, so a single run reports every mismatch.

## Possible extensions

- Negative scenarios: invalid credentials (400), `/auth/me` without a token (401), unknown ids (404).
- JSON schema validation of the response contracts.
- Living-documentation or HTML reports, such as Reqnroll's report formatters or Allure.
- A CI pipeline (for example, GitHub Actions) that runs `dotnet test` on every push.

## AI disclaimer

This framework was written with the help of an AI coding assistant (GitHub Copilot). The assistant generated the project structure, feature files, step definitions, support classes and this README, and checked the expected values against the live API. I reviewed, ran and validated all the code and take responsibility for it.
