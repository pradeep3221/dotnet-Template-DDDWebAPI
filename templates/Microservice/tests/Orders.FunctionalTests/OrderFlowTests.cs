using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Orders.FunctionalTests;

public class OrderFlowTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task FullOrderLifecycle_CreateConfirmShip()
    {
        // 1. Create Order
        var createRequest = new
        {
            CustomerId = "CUST-FUNC-1",
            Items = new[] { new { ProductId = "P1", ProductName = "Widget", Quantity = 3, UnitPrice = 10.00m } }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var orderId = await createResponse.Content.ReadFromJsonAsync<Guid>();
        orderId.Should().NotBeEmpty();

        // 2. Get Order — verify Pending
        var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var order = await getResponse.Content.ReadFromJsonAsync<OrderResponse>();
        order!.Status.Should().Be("Pending");
        order.TotalAmount.Should().Be(30.00m);

        // 3. Confirm Order
        var confirmResponse = await _client.PutAsJsonAsync(
            $"/api/v1/orders/{orderId}", new { Status = "Confirmed" });
        confirmResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 4. Ship Order
        var shipResponse = await _client.PutAsJsonAsync(
            $"/api/v1/orders/{orderId}", new { Status = "Shipped" });
        shipResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // 5. Verify final state
        var finalResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        var finalOrder = await finalResponse.Content.ReadFromJsonAsync<OrderResponse>();
        finalOrder!.Status.Should().Be("Shipped");
    }

    [Fact]
    public async Task CancelOrder_AfterCreate_Succeeds()
    {
        var createRequest = new
        {
            CustomerId = "CUST-FUNC-2",
            Items = new[] { new { ProductId = "P2", ProductName = "Gadget", Quantity = 1, UnitPrice = 25.00m } }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", createRequest);
        var orderId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        var cancelResponse = await _client.PutAsJsonAsync(
            $"/api/v1/orders/{orderId}", new { Status = "Cancelled" });
        cancelResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task DeleteOrder_ThenGetReturnsNotFound()
    {
        var createRequest = new
        {
            CustomerId = "CUST-FUNC-3",
            Items = new[] { new { ProductId = "P3", ProductName = "Thingamajig", Quantity = 1, UnitPrice = 5.00m } }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/v1/orders", createRequest);
        var orderId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        var deleteResponse = await _client.DeleteAsync($"/api/v1/orders/{orderId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var getResponse = await _client.GetAsync($"/api/v1/orders/{orderId}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

internal record OrderResponse(Guid Id, string CustomerId, DateTime OrderDate, string Status, decimal TotalAmount);
