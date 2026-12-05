using System.Net;
using Orders.API.Dtos;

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
        var response = await _http.GetAsync($"api/products/{productId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<CatalogProductDto>();
    }
}