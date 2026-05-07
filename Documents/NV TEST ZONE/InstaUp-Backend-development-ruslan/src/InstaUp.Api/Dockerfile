# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy csproj files for all projects to take advantage of Docker caching
COPY ["src/InstaUp.Api/InstaUp.Api.csproj", "src/InstaUp.Api/"]
COPY ["src/InstaUp.Application/InstaUp.Application.csproj", "src/InstaUp.Application/"]
COPY ["src/InstaUp.Domain/InstaUp.Domain.csproj", "src/InstaUp.Domain/"]
COPY ["src/InstaUp.Infrastructure/InstaUp.Infrastructure.csproj", "src/InstaUp.Infrastructure/"]
COPY ["src/InstaUp.Contracts/InstaUp.Contracts.csproj", "src/InstaUp.Contracts/"]

# Restore dependencies
RUN dotnet restore "src/InstaUp.Api/InstaUp.Api.csproj"

# Copy the rest of the source code
COPY . .

# Build and publish
WORKDIR "/src/src/InstaUp.Api"
RUN dotnet publish "InstaUp.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Stage 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080

COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "InstaUp.Api.dll"]
