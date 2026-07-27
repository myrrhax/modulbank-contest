using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ModulbankContest.Api.Dto;
using ModulbankContest.Api.Options;
using ModulbankContest.Api.Services;

namespace ModulbankContest.Api.Controllers;

[ApiController]
[Route("operations")]
public sealed class OperationsController(
    IOperationService operationService,
    IValidator<CreateOperationRequest> validator,
    IOptions<OperationsOptions> options) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(OperationDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CreateAsync(
        [FromBody] CreateOperationRequest request,
        CancellationToken cancellationToken)
    {
        var validationResult = await validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            foreach (var error in validationResult.Errors)
            {
                ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
            }

            return ValidationProblem(ModelState);
        }

        try
        {
            var operation = await operationService.CreateAsync(request, cancellationToken);
            return Created($"/operations/{operation.OperationId}", operation); // ToDo Change to valid endpoint
        }
        catch (OperationAlreadyExistsException exception)
        {
            return Conflict(new ProblemDetails
            {
                Title = options.Value.ConflictTitle,
                Detail = exception.Message,
                Status = StatusCodes.Status409Conflict,
                Instance = HttpContext.Request.Path
            });
        }
    }

    /// <summary>
    /// Returns operation history events ordered by event id.
    /// </summary>
    /// <param name="id">Operation id.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>History events for the operation.</returns>
    [HttpGet("{id}/events")]
    [ProducesResponseType(typeof(IReadOnlyCollection<OperationEventDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<OperationEventDto>>> GetEventsAsync(
        string id,
        CancellationToken cancellationToken)
    {
        var events = await operationService.GetEventsAsync(id, cancellationToken);
        return Ok(events);
    }
}
