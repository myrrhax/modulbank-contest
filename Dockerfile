FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ModulbankContest.slnx ./
COPY ModulbankContest.Api/ModulbankContest.Api.csproj ModulbankContest.Api/
RUN dotnet restore ModulbankContest.Api/ModulbankContest.Api.csproj

COPY ModulbankContest.Api/ ModulbankContest.Api/
RUN dotnet publish ModulbankContest.Api/ModulbankContest.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "ModulbankContest.Api.dll"]
