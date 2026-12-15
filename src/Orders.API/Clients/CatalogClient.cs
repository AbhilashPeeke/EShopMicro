using System.Net;
using Orders.API.Dtos;
using Orders.API.Exceptions;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Orders.API.Clients;

public class CatalogClient : ICatalogClient
{
    private readonly HttpClient _http;

    public CatalogClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<CatalogProductDto?> GetProductAsync(int productId)
    {
        try
        {
            var response = await _http.GetAsync($"api/products/{productId}");

            if (response.StatusCode == HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<CatalogProductDto>();
        }
        catch (Exception ex) when (
            ex is HttpRequestException or BrokenCircuitException
               or TimeoutRejectedException or TaskCanceledException)
        {
            throw new CatalogUnavailableException("Catalog service is currently unavailable.", ex);
        }
    }
}