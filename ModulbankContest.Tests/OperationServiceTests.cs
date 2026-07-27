using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using ModulbankContest.Api.Dto;
using ModulbankContest.Api.Data;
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
            ConflictTitle = "Operation already exists"
        });

        return new OperationService(context, options, NullLogger<OperationService>.Instance);
    }
}
