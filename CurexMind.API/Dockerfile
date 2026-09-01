# Multi-stage Dockerfile for ASP.NET Core 9.0 Web API
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project file and restore dependencies
COPY ["CurexMind.API/CurexMind.API.csproj", "CurexMind.API/"]
RUN dotnet restore "CurexMind.API/CurexMind.API.csproj"

# Copy source code and build
COPY ["CurexMind.API/", "CurexMind.API/"]
WORKDIR "/src/CurexMind.API"
RUN dotnet build "CurexMind.API.csproj" -c Release -o /app/build

# Publish release output
FROM build AS publish
RUN dotnet publish "CurexMind.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime Image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 5252
ENV ASPNETCORE_URLS=http://+:5252
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "CurexMind.API.dll"]
