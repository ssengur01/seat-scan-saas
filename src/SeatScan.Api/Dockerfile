# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["SeatScan.sln", "./"]
COPY ["src/SeatScan.Api/SeatScan.Api.csproj", "src/SeatScan.Api/"]
COPY ["src/SeatScan.Core/SeatScan.Core.csproj", "src/SeatScan.Core/"]
COPY ["src/SeatScan.Infrastructure/SeatScan.Infrastructure.csproj", "src/SeatScan.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "src/SeatScan.Api/SeatScan.Api.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/src/SeatScan.Api"
RUN dotnet build "SeatScan.Api.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "SeatScan.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create non-root user
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

# Copy published files
COPY --from=publish /app/publish .

# Expose port
EXPOSE 8080

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:8080/health || exit 1

ENTRYPOINT ["dotnet", "SeatScan.Api.dll"]
