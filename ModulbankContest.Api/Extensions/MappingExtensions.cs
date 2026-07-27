using System.Globalization;
using ModulbankContest.Api.Dto;
using ModulbankContest.Api.Entities;

namespace ModulbankContest.Api.Extensions;

public static class MappingExtensions
{
    public static OperationDto ToDto(this Operation operation)
    {
        return new OperationDto(
            operation.OperationId,
            operation.Amount.ToString("F2", CultureInfo.InvariantCulture),
            operation.Currency,
            operation.Description,
            operation.Status,
            operation.ProviderPaymentId);
    }

    public static OperationEventDto ToDto(this OperationEvent operationEvent)
    {
        return new OperationEventDto(
            operationEvent.EventId,
            operationEvent.Type,
            operationEvent.FromStatus,
            operationEvent.ToStatus,
            operationEvent.Message,
            operationEvent.OccuredAt);
    }
}
