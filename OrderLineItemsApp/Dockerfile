FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["OrderLineItemsApp.Worker/OrderLineItemsApp.Worker.csproj", "OrderLineItemsApp.Worker/"]
COPY ["OrderLineItemsApp.Domain/OrderLineItemsApp.Domain.csproj", "OrderLineItemsApp.Domain/"]
COPY ["OrderLineItemsApp.Application/OrderLineItemsApp.Application.csproj", "OrderLineItemsApp.Application/"]
COPY ["OrderLineItemsApp.Infrastructure/OrderLineItemsApp.Infrastructure.csproj", "OrderLineItemsApp.Infrastructure/"]
RUN dotnet restore "OrderLineItemsApp.Worker/OrderLineItemsApp.Worker.csproj"
COPY . .
WORKDIR "/src/OrderLineItemsApp.Worker"
RUN dotnet build "OrderLineItemsApp.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "OrderLineItemsApp.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderLineItemsApp.Worker.dll"]
