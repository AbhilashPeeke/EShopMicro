using Orders.API.Dtos;

namespace Orders.API.Clients;

public interface ICatalogClient
{
    Task<CatalogProductDto?> GetProductAsync(int productId);
}