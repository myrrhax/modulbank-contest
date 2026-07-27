using System.Globalization;
using FluentValidation;
using Microsoft.Extensions.Options;
using ModulbankContest.Api.Dto;
using ModulbankContest.Api.Options;

namespace ModulbankContest.Api.Validators;

public sealed class CreateOperationRequestValidator : AbstractValidator<CreateOperationRequest>
{
    public CreateOperationRequestValidator(IOptions<OperationsOptions> options)
    {
        RuleFor(request => request.OperationId)
            .NotEmpty();

        RuleFor(request => request.Amount)
            .NotEmpty()
            .Must(BePositiveAmountWithValidScale);

        RuleFor(request => request.Currency)
            .NotEmpty()
            .Must(currency => options.Value.SupportedCurrencies.Contains(currency, StringComparer.Ordinal))
            .WithMessage(options.Value.UnsupportedCurrencyMessage);
    }

    private static bool BePositiveAmountWithValidScale(string amount)
    {
        if (!decimal.TryParse(
                amount,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out var value))
        {
            return false;
        }

        if (value <= 0)
        {
            return false;
        }

        var pointIndex = amount.IndexOf('.', StringComparison.Ordinal);
        return pointIndex < 0 || amount.Length - pointIndex - 1 <= 2;
    }
}
