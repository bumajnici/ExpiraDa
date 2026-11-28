FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ExpiraDa.slnx", "./"]
COPY ["Directory.Packages.props", "./"]
COPY ["Directory.Build.props", "./"]
COPY ["src/ExpiraDa.Shared.Kernel/ExpiraDa.Shared.Kernel.csproj", "src/ExpiraDa.Shared.Kernel/"]
COPY ["src/Modules/Users/ExpiraDa.Users.Domain/ExpiraDa.Users.Domain.csproj", "src/Modules/Users/ExpiraDa.Users.Domain/"]
COPY ["src/Modules/Users/ExpiraDa.Users.Application/ExpiraDa.Users.Application.csproj", "src/Modules/Users/ExpiraDa.Users.Application/"]
COPY ["src/Modules/Users/ExpiraDa.Users.Infrastructure/ExpiraDa.Users.Infrastructure.csproj", "src/Modules/Users/ExpiraDa.Users.Infrastructure/"]
COPY ["src/Modules/Inventory/ExpiraDa.Inventory.Domain/ExpiraDa.Inventory.Domain.csproj", "src/Modules/Inventory/ExpiraDa.Inventory.Domain/"]
COPY ["src/Modules/Inventory/ExpiraDa.Inventory.Application/ExpiraDa.Inventory.Application.csproj", "src/Modules/Inventory/ExpiraDa.Inventory.Application/"]
COPY ["src/Modules/Inventory/ExpiraDa.Inventory.Infrastructure/ExpiraDa.Inventory.Infrastructure.csproj", "src/Modules/Inventory/ExpiraDa.Inventory.Infrastructure/"]
COPY ["src/Modules/Notifications/ExpiraDa.Notifications.Domain/ExpiraDa.Notifications.Domain.csproj", "src/Modules/Notifications/ExpiraDa.Notifications.Domain/"]
COPY ["src/Modules/Notifications/ExpiraDa.Notifications.Application/ExpiraDa.Notifications.Application.csproj", "src/Modules/Notifications/ExpiraDa.Notifications.Application/"]
COPY ["src/Modules/Notifications/ExpiraDa.Notifications.Infrastructure/ExpiraDa.Notifications.Infrastructure.csproj", "src/Modules/Notifications/ExpiraDa.Notifications.Infrastructure/"]
COPY ["src/ExpiraDa.WebApi/ExpiraDa.WebApi.csproj", "src/ExpiraDa.WebApi/"]
RUN dotnet restore "src/ExpiraDa.WebApi/ExpiraDa.WebApi.csproj"
COPY . .
RUN dotnet build "src/ExpiraDa.WebApi/ExpiraDa.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "src/ExpiraDa.WebApi/ExpiraDa.WebApi.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false --no-restore

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ExpiraDa.WebApi.dll"]
