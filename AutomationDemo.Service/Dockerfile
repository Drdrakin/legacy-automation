FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AutomationDemo.Service/AutomationDemo.Service.csproj", "AutomationDemo.Service/"]
RUN dotnet restore "AutomationDemo.Service/AutomationDemo.Service.csproj"
COPY . .
WORKDIR "/src/AutomationDemo.Service"
RUN dotnet build "./AutomationDemo.Service.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AutomationDemo.Service.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AutomationDemo.Service.dll"]
