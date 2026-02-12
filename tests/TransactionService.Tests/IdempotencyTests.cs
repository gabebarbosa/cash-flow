using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using TransactionService.Api.Contracts;
using Xunit;

namespace TransactionService.Tests;

public sealed class IdempotencyTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public IdempotencyTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Mesma_key_mesmo_payload_deve_retornar_mesma_resposta()
    {
        var client = _factory.CreateClient();

        var merchantId = Guid.NewGuid();
        var req = new CreateTransactionRequest(merchantId, "credit", 10m, DateOnly.FromDateTime(DateTime.UtcNow), "t1");

        var key = Guid.NewGuid().ToString("N");

        var r1 = new HttpRequestMessage(HttpMethod.Post, "/transactions");
        r1.Headers.Add("Idempotency-Key", key);
        r1.Content = JsonContent.Create(req);

        var resp1 = await client.SendAsync(r1);
        Assert.Equal(HttpStatusCode.Created, resp1.StatusCode);
        var body1 = await resp1.Content.ReadFromJsonAsync<TransactionResponse>();

        var r2 = new HttpRequestMessage(HttpMethod.Post, "/transactions");
        r2.Headers.Add("Idempotency-Key", key);
        r2.Content = JsonContent.Create(req);

        var resp2 = await client.SendAsync(r2);
        Assert.Equal(HttpStatusCode.Created, resp2.StatusCode);
        var body2 = await resp2.Content.ReadFromJsonAsync<TransactionResponse>();

        Assert.NotNull(body1);
        Assert.NotNull(body2);
        Assert.Equal(body1!.Id, body2!.Id);
    }

    [Fact]
    public async Task Mesma_key_payload_diferente_deve_retornar_409()
    {
        var client = _factory.CreateClient();

        var merchantId = Guid.NewGuid();
        var key = Guid.NewGuid().ToString("N");

        var req1 = new CreateTransactionRequest(merchantId, "credit", 10m, DateOnly.FromDateTime(DateTime.UtcNow), "t1");
        var req2 = new CreateTransactionRequest(merchantId, "credit", 11m, DateOnly.FromDateTime(DateTime.UtcNow), "t2");

        var r1 = new HttpRequestMessage(HttpMethod.Post, "/transactions");
        r1.Headers.Add("Idempotency-Key", key);
        r1.Content = JsonContent.Create(req1);

        var resp1 = await client.SendAsync(r1);
        Assert.Equal(HttpStatusCode.Created, resp1.StatusCode);

        var r2 = new HttpRequestMessage(HttpMethod.Post, "/transactions");
        r2.Headers.Add("Idempotency-Key", key);
        r2.Content = JsonContent.Create(req2);

        var resp2 = await client.SendAsync(r2);
        Assert.Equal(HttpStatusCode.Conflict, resp2.StatusCode);
        Assert.Equal("application/problem+json", resp2.Content.Headers.ContentType?.MediaType);
    }
}
