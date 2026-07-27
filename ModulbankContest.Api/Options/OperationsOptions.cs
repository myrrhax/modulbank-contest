namespace ModulbankContest.Api.Options;

public sealed class OperationsOptions
{
    public const string SectionName = "Operations";

    public string[] SupportedCurrencies { get; init; } = [];

    public string DefaultStatus { get; init; } = string.Empty;

    public string UnsupportedCurrencyMessage { get; init; } = string.Empty;

    public string ConflictTitle { get; init; } = string.Empty;

    public string CreateHistoryMessage { get; init; } = string.Empty;
}
