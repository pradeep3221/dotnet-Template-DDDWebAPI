using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace ModularMonolith.IntegrationTests.Orders.API;

public class OrdersApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Get_Orders_Returns_200()
    {
        var response = await _client.GetAsync("/api/v1/orders?page=1&pageSize=10");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Get_NonExistent_Order_Returns_404()
    {
        var response = await _client.GetAsync($"/api/v1/orders/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Post_Valid_Order_Returns_201()
    {
        var request = new
        {
            CustomerName = "Integration Test",
            ShippingAddress = "Test Address",
            Items = new[] { new { ProductName = "Item1", Quantity = 1, UnitPrice = 10.0 } }
        };

        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        response.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task Post_Invalid_Order_Returns_ProblemDetails()
    {
        var request = new { CustomerName = "", ShippingAddress = "", Items = Array.Empty<object>() };

        var response = await _client.PostAsJsonAsync("/api/v1/orders", request);
        response.StatusCode.Should().BeOneOf(HttpStatusCode.UnprocessableEntity, HttpStatusCode.BadRequest);
        response.Content.Headers.ContentType!.MediaType.Should().Contain("json");
    }

    [Fact]
    public async Task Delete_NonExistent_Order_Returns_404()
    {
        var response = await _client.DeleteAsync($"/api/v1/orders/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}
