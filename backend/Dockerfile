FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY Paschoalotto.Debts.sln ./
COPY src/Paschoalotto.Debts.Domain/Paschoalotto.Debts.Domain.csproj src/Paschoalotto.Debts.Domain/
COPY src/Paschoalotto.Debts.Application/Paschoalotto.Debts.Application.csproj src/Paschoalotto.Debts.Application/
COPY src/Paschoalotto.Debts.Infrastructure/Paschoalotto.Debts.Infrastructure.csproj src/Paschoalotto.Debts.Infrastructure/
COPY src/Paschoalotto.Debts.Api/Paschoalotto.Debts.Api.csproj src/Paschoalotto.Debts.Api/
COPY tests/Paschoalotto.Debts.UnitTests/Paschoalotto.Debts.UnitTests.csproj tests/Paschoalotto.Debts.UnitTests/

RUN dotnet restore Paschoalotto.Debts.sln

COPY src/ src/
RUN dotnet publish src/Paschoalotto.Debts.Api/Paschoalotto.Debts.Api.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "Paschoalotto.Debts.Api.dll"]
