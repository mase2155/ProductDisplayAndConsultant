# Stage 1: Build & Publish
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["Group1_VHVL_K64/Group1_VHVL_K64.csproj", "Group1_VHVL_K64/"]
RUN dotnet restore "Group1_VHVL_K64/Group1_VHVL_K64.csproj"

COPY ["Group1_VHVL_K64/", "Group1_VHVL_K64/"]
WORKDIR "/src/Group1_VHVL_K64"
RUN dotnet publish "Group1_VHVL_K64.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DATA_PROTECTION_KEYS_PATH=/app/keys

RUN mkdir -p /app/keys && chown -R $APP_UID:$APP_UID /app/keys

COPY --from=build /app/publish .

USER $APP_UID
EXPOSE 8080

ENTRYPOINT ["dotnet", "Group1_VHVL_K64.dll"]
