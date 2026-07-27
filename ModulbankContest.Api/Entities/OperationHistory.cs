namespace ModulbankContest.Api.Entities;

public sealed class OperationHistory
{
    public long EventId { get; init; }

    public required string OperationId { get; init; }

    public OperationStatus Type { get; init; }

    public OperationStatus? FromStatus { get; init; }

    public OperationStatus ToStatus { get; init; }

    public required string Message { get; init; }

    public DateTimeOffset OccuredAt { get; init; }

    public Operation? Operation { get; init; }
}
