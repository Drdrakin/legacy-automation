FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["AutomationDemo.Worker/AutomationDemo.Worker.csproj", "AutomationDemo.Worker/"]
RUN dotnet restore "AutomationDemo.Worker/AutomationDemo.Worker.csproj"
COPY . .
WORKDIR "/src/AutomationDemo.Worker"
RUN dotnet build "./AutomationDemo.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AutomationDemo.Worker.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AutomationDemo.Worker.dll"]
