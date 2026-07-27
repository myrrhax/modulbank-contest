using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ModulbankContest.Api;
using ModulbankContest.Api.Dto;
using ModulbankContest.Api.Data;
using ModulbankContest.Api.Entities;
using ModulbankContest.Api.Options;
using ModulbankContest.Api.Services;

namespace ModulbankContest.Tests;

public sealed class OperationServiceTests
{
    [Fact]
    public async Task CreateAsync_SavesOperationAndReturnsCreatedDto()
    {
        await using var context = CreateContext();
        var service = CreateService(context);
        var request = new CreateOperationRequest("operation-123", "1000.00", "RUB", "Оплата заказа");

        var result = await service.CreateAsync(request, CancellationToken.None);

        Assert.Equal("operation-123", result.OperationId);
        Assert.Equal("1000.00", result.Amount);
        Assert.Equal("RUB", result.Currency);
        Assert.Equal("Оплата заказа", result.Description);
        Assert.Equal(OperationStatus.CREATED, result.Status);
        Assert.Null(result.ProviderPaymentId);
        Assert.Equal(1, await context.Operations.CountAsync(CancellationToken.None));
        var operationEvent = await context.OperationEvents.SingleAsync(CancellationToken.None);
        Assert.Equal("operation-123", operationEvent.OperationId);
        Assert.Equal(OperationStatus.CREATED, operationEvent.Type);
        Assert.Null(operationEvent.FromStatus);
        Assert.Equal(OperationStatus.CREATED, operationEvent.ToStatus);
        Assert.Equal("Operation created.", operationEvent.Message);
    }

    [Fact]
    public async Task CreateAsync_WhenOperationAlreadyExists_ThrowsConflictException()
    {
        await using var context = CreateContext();
        var service = CreateService(context);
        var request = new CreateOperationRequest("operation-123", "1000.00", "RUB", null);

        await service.CreateAsync(request, CancellationToken.None);

        await Assert.ThrowsAsync<OperationAlreadyExistsException>(
            () => service.CreateAsync(request, CancellationToken.None));

        Assert.Equal(1, await context.OperationEvents.CountAsync(CancellationToken.None));
    }

    [Fact]
    public async Task GetEventsAsync_ReturnsOperationEventsSortedByEventId()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        context.Operations.Add(new Operation
        {
            OperationId = "operation-123",
            Amount = 1000m,
            Currency = "RUB",
            Description = null,
            Status = OperationStatus.PROCESSING,
            ProviderPaymentId = null,
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        });
        context.OperationEvents.AddRange(
            new OperationEvent
            {
                EventId = 2,
                OperationId = "operation-123",
                Type = OperationStatus.PROCESSING,
                FromStatus = OperationStatus.CREATED,
                ToStatus = OperationStatus.PROCESSING,
                Message = "Processing started",
                OccuredAt = DateTimeOffset.Parse("2026-07-15T12:01:00Z")
            },
            new OperationEvent
            {
                EventId = 1,
                OperationId = "operation-123",
                Type = OperationStatus.CREATED,
                FromStatus = null,
                ToStatus = OperationStatus.CREATED,
                Message = "Operation created",
                OccuredAt = DateTimeOffset.Parse("2026-07-15T12:00:00Z")
            });
        await context.SaveChangesAsync(CancellationToken.None);

        var events = await service.GetEventsAsync("operation-123", CancellationToken.None);

        Assert.Collection(
            events,
            first =>
            {
                Assert.Equal(1, first.EventId);
                Assert.Equal(OperationStatus.CREATED, first.Type);
                Assert.Null(first.FromStatus);
                Assert.Equal(OperationStatus.CREATED, first.ToStatus);
                Assert.Equal("Operation created", first.Message);
                Assert.Equal(DateTimeOffset.Parse("2026-07-15T12:00:00Z"), first.OccurredAt);
            },
            second =>
            {
                Assert.Equal(2, second.EventId);
                Assert.Equal(OperationStatus.PROCESSING, second.Type);
                Assert.Equal(OperationStatus.CREATED, second.FromStatus);
                Assert.Equal(OperationStatus.PROCESSING, second.ToStatus);
                Assert.Equal("Processing started", second.Message);
                Assert.Equal(DateTimeOffset.Parse("2026-07-15T12:01:00Z"), second.OccurredAt);
            });
    }

    private static OperationsDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<OperationsDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new OperationsDbContext(options);
    }

    private static OperationService CreateService(OperationsDbContext context)
    {
        var options = Options.Create(new OperationsOptions
        {
            SupportedCurrencies = ["RUB"],
            DefaultStatus = "CREATED",
            UnsupportedCurrencyMessage = "Currency is not supported.",
            ConflictTitle = "Operation already exists",
            CreateHistoryMessage = "Operation created."
        });

        return new OperationService(context, options, NullLogger<OperationService>.Instance);
    }
}
