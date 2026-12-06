# Build the ASP.NET Core API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["TeamFlowLite.Api.csproj", "./"]
RUN dotnet restore "TeamFlowLite.Api.csproj"

COPY . .
RUN dotnet publish "TeamFlowLite.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

# Run the published API
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

# Railway provides PORT at runtime. Fall back to 8080 for local Docker runs.
ENTRYPOINT ["sh", "-c", "dotnet TeamFlowLite.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
