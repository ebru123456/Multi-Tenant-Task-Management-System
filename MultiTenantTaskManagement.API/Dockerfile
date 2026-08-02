# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copy solution and project files for restoring dependencies
COPY MultiTenantTaskManagement.sln .
COPY MultiTenantTaskManagement.Core/MultiTenantTaskManagement.Core.csproj MultiTenantTaskManagement.Core/
COPY MultiTenantTaskManagement.Application/MultiTenantTaskManagement.Application.csproj MultiTenantTaskManagement.Application/
COPY MultiTenantTaskManagement.Infrastructure/MultiTenantTaskManagement.Infrastructure.csproj MultiTenantTaskManagement.Infrastructure/
COPY MultiTenantTaskManagement.API/MultiTenantTaskManagement.API.csproj MultiTenantTaskManagement.API/

RUN dotnet restore MultiTenantTaskManagement.sln

# Copy all source files and publish
COPY . .
WORKDIR /source/MultiTenantTaskManagement.API
RUN dotnet publish -c Release -o /app

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MultiTenantTaskManagement.API.dll"]
