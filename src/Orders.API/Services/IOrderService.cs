using Orders.API.Dtos;

namespace Orders.API.Services;

public interface IOrderService
{
    Task<List<OrderDto>> GetAllAsync();
    Task<OrderDto?> GetByIdAsync(int id);
    Task<OrderResult> CreateAsync(CreateOrderDto dto);
}