using ModulbankContest.Api.Entities;

namespace ModulbankContest.Api.Dto;

public sealed record OperationEventDto(
    long EventId,
    OperationStatus Type,
    OperationStatus? FromStatus,
    OperationStatus ToStatus,
    string Message,
    DateTimeOffset OccurredAt);
