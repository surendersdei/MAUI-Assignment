FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["AbhaMicroservice.API/AbhaMicroservice.API.csproj", "AbhaMicroservice.API/"]
COPY ["AbhaMicroservice.Application/AbhaMicroservice.Application.csproj", "AbhaMicroservice.Application/"]
COPY ["AbhaMicroservice.Infrastructure/AbhaMicroservice.Infrastructure.csproj", "AbhaMicroservice.Infrastructure/"]
COPY ["AbhaMicroservice.Domain/AbhaMicroservice.Domain.csproj", "AbhaMicroservice.Domain/"]

RUN dotnet restore "AbhaMicroservice.API/AbhaMicroservice.API.csproj"

COPY . .
WORKDIR "/src/AbhaMicroservice.API"
RUN dotnet build "AbhaMicroservice.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "AbhaMicroservice.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Create non-root user for security
RUN adduser --disabled-password --gecos '' appuser && chown -R appuser /app
USER appuser

ENTRYPOINT ["dotnet", "AbhaMicroservice.API.dll"]
