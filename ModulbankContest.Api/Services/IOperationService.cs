using ModulbankContest.Api.Dto;

namespace ModulbankContest.Api.Services;

public interface IOperationService
{
    Task<OperationDto> CreateAsync(CreateOperationRequest request, CancellationToken cancellationToken);
}
