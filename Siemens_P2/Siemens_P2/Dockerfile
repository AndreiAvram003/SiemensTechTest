FROM mcr.microsoft.com/dotnet/runtime:7.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Siemens_P2/Siemens_P2.csproj", "Siemens_P2/"]
RUN dotnet restore "Siemens_P2/Siemens_P2.csproj"
COPY . .
WORKDIR "/src/Siemens_P2"
RUN dotnet build "Siemens_P2.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Siemens_P2.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Siemens_P2.dll"]
