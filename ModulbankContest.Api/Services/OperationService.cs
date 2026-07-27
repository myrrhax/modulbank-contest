using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ModulbankContest.Api.Dto;
using ModulbankContest.Api.Data;
using ModulbankContest.Api.Entities;
using ModulbankContest.Api.Options;
using Npgsql;
using System.Globalization;

namespace ModulbankContest.Api.Services;

public sealed class OperationService(
    OperationsDbContext dbContext,
    IOptions<OperationsOptions> options,
    ILogger<OperationService> logger) : IOperationService
{
    public async Task<OperationDto> CreateAsync(
        CreateOperationRequest request,
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Creating operation {OperationId}", request.OperationId);

        await using var transaction = dbContext.Database.IsRelational()
            ? await dbContext.Database.BeginTransactionAsync(cancellationToken)
            : null;

        try
        {
            if (await dbContext.Operations.AnyAsync(
                    operation => operation.OperationId == request.OperationId,
                    cancellationToken))
            {
                logger.LogWarning("Operation {OperationId} already exists", request.OperationId);
                throw new OperationAlreadyExistsException(request.OperationId);
            }

            var now = DateTimeOffset.UtcNow;
            var status = ParseDefaultStatus();
            var operation = new Operation
            {
                OperationId = request.OperationId,
                Amount = decimal.Parse(request.Amount, CultureInfo.InvariantCulture),
                Currency = request.Currency,
                Description = request.Description,
                Status = status,
                ProviderPaymentId = null,
                CreatedAt = now,
                UpdatedAt = now
            };

            var history = new OperationHistory
            {
                OperationId = operation.OperationId,
                Type = status,
                FromStatus = null,
                ToStatus = status,
                Message = options.Value.CreateHistoryMessage,
                OccuredAt = now
            };

            dbContext.Operations.Add(operation);
            dbContext.OperationHistory.Add(history);
            await dbContext.SaveChangesAsync(cancellationToken);

            if (transaction is not null)
            {
                await transaction.CommitAsync(cancellationToken);
            }

            logger.LogInformation("Operation {OperationId} created", operation.OperationId);
            return ToDto(operation);
        }
        catch (DbUpdateException exception) when (IsUniqueConstraintViolation(exception))
        {
            logger.LogWarning(exception, "Operation with Id {OperationId} already exists", request.OperationId);
            throw new OperationAlreadyExistsException(request.OperationId);
        }
    }

    private OperationStatus ParseDefaultStatus()
    {
        return Enum.TryParse<OperationStatus>(options.Value.DefaultStatus, ignoreCase: false, out var status)
            ? status
            : OperationStatus.CREATED;
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.UniqueViolation;
    }

    private static OperationDto ToDto(Operation operation)
    {
        return new OperationDto(
            operation.OperationId,
            operation.Amount.ToString("F2", CultureInfo.InvariantCulture),
            operation.Currency,
            operation.Description,
            operation.Status,
            operation.ProviderPaymentId);
    }
}
