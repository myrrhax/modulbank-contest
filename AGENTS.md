# Use .NET Core 10 syntax and features and async await syntax, do not use .Result, .Wait() and .GetAwaiter().GetResult() and pass cancelation tokens
# Do not hardcode string in project, move them to json configuration or environment variables
# Use controllers for api and services for business logic, in service layer add logs using Serilog library
# Do not change .NET SDK
# Create unit tests for service layers
# Validate models with fluent validation