# Base image for runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Build image
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy csproj files from repo root context
COPY ["OrderLineItemsApi.Api/OrderLineItemsApi.Api.csproj", "OrderLineItemsApi.Api/"]
COPY ["OrderLineItemsApi.Application/OrderLineItemsApi.Application.csproj", "OrderLineItemsApi.Application/"]
COPY ["OrderLineItemsApi.Domain/OrderLineItemsApi.Domain.csproj", "OrderLineItemsApi.Domain/"]
COPY ["OrderLineItemsApi.Infrastructure/OrderLineItemsApi.Infrastructure.csproj", "OrderLineItemsApi.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "OrderLineItemsApi.Api/OrderLineItemsApi.Api.csproj"

# Copy the rest of the source from repo root
COPY . .

# Build the API project (which references Application, Domain, Infrastructure)
WORKDIR "/src/OrderLineItemsApi.Api"
RUN dotnet build "OrderLineItemsApi.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# Publish stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "OrderLineItemsApi.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final runtime image
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderLineItemsApi.Api.dll"]