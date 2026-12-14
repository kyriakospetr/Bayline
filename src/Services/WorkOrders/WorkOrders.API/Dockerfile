FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Services/WorkOrders/WorkOrders.API/WorkOrders.API.csproj", "Services/WorkOrders/WorkOrders.API/"]
COPY ["Services/WorkOrders/WorkOrders.Application/WorkOrders.Application.csproj", "Services/WorkOrders/WorkOrders.Application/"]
COPY ["BuildingBlocks/Blocks.EntityFramework/Blocks.EntityFramework.csproj", "BuildingBlocks/Blocks.EntityFramework/"]
COPY ["BuildingBlocks/Blocks.Domain/Blocks.Domain.csproj", "BuildingBlocks/Blocks.Domain/"]
COPY ["BuildingBlocks/Blocks.Exceptions/Blocks.Exceptions.csproj", "BuildingBlocks/Blocks.Exceptions/"]
COPY ["BuildingBlocks/Blocks.Core/Blocks.Core.csproj", "BuildingBlocks/Blocks.Core/"]
COPY ["BuildingBlocks/Blocks.MediatR/Blocks.MediatR.csproj", "BuildingBlocks/Blocks.MediatR/"]
COPY ["Services/WorkOrders/WorkOrders.Persistence/WorkOrders.Persistence.csproj", "Services/WorkOrders/WorkOrders.Persistence/"]
COPY ["Services/WorkOrders/WorkOrders.Domain/WorkOrders.Domain.csproj", "Services/WorkOrders/WorkOrders.Domain/"]
RUN dotnet restore "Services/WorkOrders/WorkOrders.API/WorkOrders.API.csproj"
COPY . .
WORKDIR "/src/Services/WorkOrders/WorkOrders.API"
RUN dotnet build "./WorkOrders.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./WorkOrders.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "WorkOrders.API.dll"]
