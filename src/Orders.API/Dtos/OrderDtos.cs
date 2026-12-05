using System.ComponentModel.DataAnnotations;

namespace Orders.API.Dtos;

public record CreateOrderDto(
    [Range(1, int.MaxValue)] int ProductId,
    [Range(1, 1000)] int Quantity);

public record OrderDto(
    int Id,
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt);

// Shape of the response we read from Catalog.API
public record CatalogProductDto(int Id, string Name, decimal Price, int Stock);

// Lets the service return either an order or an error message
public record OrderResult(OrderDto? Order, string? Error);