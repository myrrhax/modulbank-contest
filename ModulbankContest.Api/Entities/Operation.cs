namespace ModulbankContest.Api.Entities;

public sealed class Operation
{
    public required string OperationId { get; init; }

    public decimal Amount { get; init; }

    public required string Currency { get; init; }

    public string? Description { get; init; }

    public OperationStatus Status { get; init; }

    public string? ProviderPaymentId { get; init; }

    public uint Version { get; set; }

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; set; }

    public ICollection<OperationHistory> HistoryEvents { get; init; } = [];
}
