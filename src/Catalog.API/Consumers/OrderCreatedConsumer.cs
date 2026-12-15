using Catalog.API.Data;
using EShop.Contracts;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Catalog.API.Consumers;

public class OrderCreatedConsumer : IConsumer<OrderCreated>
{
    private readonly CatalogDbContext _db;
    private readonly ILogger<OrderCreatedConsumer> _logger;

    public OrderCreatedConsumer(CatalogDbContext db, ILogger<OrderCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCreated> context)
    {
        var messageId = context.MessageId
            ?? throw new InvalidOperationException("MessageId is missing.");
        var msg = context.Message;
        var cid = context.Headers.Get<string>("X-Correlation-Id") ?? "none";

        using (Serilog.Context.LogContext.PushProperty("CorrelationId", cid))
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            if (await _db.ProcessedMessages.AnyAsync(p => p.MessageId == messageId))
            {
                _logger.LogInformation("Message {MessageId} already processed, skipping.", messageId);
                return;
            }

            var updated = await _db.Products
                .Where(p => p.Id == msg.ProductId && p.Stock >= msg.Quantity)
                .ExecuteUpdateAsync(s => s.SetProperty(p => p.Stock, p => p.Stock - msg.Quantity));

            if (updated == 0)
                _logger.LogWarning("Order {OrderId}: not enough stock for product {ProductId}.",
                    msg.OrderId, msg.ProductId);
            else
                _logger.LogInformation("Order {OrderId}: reduced stock of product {ProductId} by {Qty}.",
                    msg.OrderId, msg.ProductId, msg.Quantity);

            _db.ProcessedMessages.Add(new Entities.ProcessedMessage { MessageId = messageId });
            await _db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        
    }
}