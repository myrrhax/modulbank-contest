namespace ModulbankContest.Api.Dto;

public sealed record CreateOperationRequest(
    string OperationId,
    string Amount,
    string Currency,
    string? Description);
