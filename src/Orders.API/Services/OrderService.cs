using Orders.API.Clients;
using Orders.API.Dtos;
using Orders.API.Entities;
using Orders.API.Repositories;
using MassTransit;
using EShop.Contracts;

namespace Orders.API.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _repository;
    private readonly ICatalogClient _catalog;
    private readonly IPublishEndpoint _publisher;

    public OrderService(IOrderRepository repository, ICatalogClient catalog, IPublishEndpoint publisher)
    {
        _repository = repository;
        _catalog = catalog;
        _publisher = publisher;
    }

    public async Task<List<OrderDto>> GetAllAsync()
    {
        var orders = await _repository.GetAllAsync();
        return orders.Select(ToDto).ToList();
    }

    public async Task<OrderDto?> GetByIdAsync(int id)
    {
        var order = await _repository.GetByIdAsync(id);
        return order is null ? null : ToDto(order);
    }

    public async Task<OrderResult> CreateAsync(CreateOrderDto dto)
    {
        var product = await _catalog.GetProductAsync(dto.ProductId);
        if (product is null)
            return new OrderResult(null, $"Product {dto.ProductId} not found.");

        if (product.Stock < dto.Quantity)
            return new OrderResult(null, $"Only {product.Stock} unit(s) of '{product.Name}' in stock.");

        var order = new Order
        {
            ProductId = product.Id,
            ProductName = product.Name,
            UnitPrice = product.Price,
            Quantity = dto.Quantity,
            TotalAmount = product.Price * dto.Quantity,
            Status = OrderStatus.Pending
        };

        await _repository.AddAsync(order);
        await _publisher.Publish(new OrderCreated(order.Id, order.ProductId, order.Quantity, order.CreatedAt));
        return new OrderResult(ToDto(order), null);
    }

    private static OrderDto ToDto(Order o) =>
        new(o.Id, o.ProductId, o.ProductName, o.UnitPrice, o.Quantity,
            o.TotalAmount, o.Status.ToString(), o.CreatedAt);
}