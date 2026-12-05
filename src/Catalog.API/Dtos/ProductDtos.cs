using System.ComponentModel.DataAnnotations;

namespace Catalog.API.Dtos;

public record ProductDto(int Id, string Name, decimal Price, int Stock);

public record CreateProductDto(
    [Required, StringLength(200)] string Name,
    [Range(0.01, 1000000)] decimal Price,
    [Range(0, int.MaxValue)] int Stock);

public record UpdateProductDto(
    [Required, StringLength(200)] string Name,
    [Range(0.01, 1000000)] decimal Price,
    [Range(0, int.MaxValue)] int Stock);