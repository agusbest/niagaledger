FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY src/NiagaLedger.Api/NiagaLedger.Api.csproj src/NiagaLedger.Api/
RUN dotnet restore src/NiagaLedger.Api/NiagaLedger.Api.csproj
COPY src/NiagaLedger.Api/ src/NiagaLedger.Api/
RUN dotnet publish src/NiagaLedger.Api/NiagaLedger.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "NiagaLedger.Api.dll"]
