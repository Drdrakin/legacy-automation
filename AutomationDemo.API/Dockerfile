FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AutomationDemo.API/AutomationDemo.API.csproj", "AutomationDemo.API/"]
COPY ["AutomationDemo.Infrastructure/AutomationDemo.Infrastructure.csproj", "AutomationDemo.Infrastructure/"]
RUN dotnet restore "AutomationDemo.API/AutomationDemo.API.csproj"
COPY . .
WORKDIR "/src/AutomationDemo.API"
RUN dotnet build "./AutomationDemo.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AutomationDemo.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AutomationDemo.API.dll"]
