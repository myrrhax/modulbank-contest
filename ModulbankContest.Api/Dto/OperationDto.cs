
using ModulbankContest.Api.Entities;

namespace ModulbankContest.Api.Dto;

public sealed record OperationDto(
    string OperationId,
    string Amount,
    string Currency,
    string? Description,
    OperationStatus Status,
    string? ProviderPaymentId);
