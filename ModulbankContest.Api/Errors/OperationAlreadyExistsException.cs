namespace ModulbankContest.Api;

public sealed class OperationAlreadyExistsException(string operationId)
    : Exception($"Operation '{operationId}' already exists.");
