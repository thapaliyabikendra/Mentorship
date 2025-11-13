# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["src/TaskManagementSystem.Domain.Shared/TaskManagementSystem.Domain.Shared.csproj", "src/TaskManagementSystem.Domain.Shared/"]
COPY ["src/TaskManagementSystem.Domain/TaskManagementSystem.Domain.csproj", "src/TaskManagementSystem.Domain/"]
COPY ["src/TaskManagementSystem.Application.Contracts/TaskManagementSystem.Application.Contracts.csproj", "src/TaskManagementSystem.Application.Contracts/"]
COPY ["src/TaskManagementSystem.Application/TaskManagementSystem.Application.csproj", "src/TaskManagementSystem.Application/"]
COPY ["src/TaskManagementSystem.EntityFrameworkCore/TaskManagementSystem.EntityFrameworkCore.csproj", "src/TaskManagementSystem.EntityFrameworkCore/"]
COPY ["src/TaskManagementSystem.HttpApi/TaskManagementSystem.HttpApi.csproj", "src/TaskManagementSystem.HttpApi/"]
COPY ["src/TaskManagementSystem.HttpApi.Host/TaskManagementSystem.HttpApi.Host.csproj", "src/TaskManagementSystem.HttpApi.Host/"]

# Restore dependencies
RUN dotnet restore "src/TaskManagementSystem.HttpApi.Host/TaskManagementSystem.HttpApi.Host.csproj"

# Copy all source files
COPY . .

# Build the application
WORKDIR "/src/src/TaskManagementSystem.HttpApi.Host"
RUN dotnet build "TaskManagementSystem.HttpApi.Host.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "TaskManagementSystem.HttpApi.Host.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Create non-root user for security
RUN groupadd -r appuser && useradd -r -g appuser appuser

# Install PostgreSQL client tools (for health checks)
RUN apt-get update && \
    apt-get install -y postgresql-client && \
    rm -rf /var/lib/apt/lists/*

# Copy published application
COPY --from=publish /app/publish .

# Set ownership to non-root user
RUN chown -R appuser:appuser /app

# Switch to non-root user
USER appuser

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Environment variables
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl --fail http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "TaskManagementSystem.HttpApi.Host.dll"]