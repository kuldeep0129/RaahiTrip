
# =====================================
# STAGE 1: BUILD APPLICATION
# =====================================
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build

WORKDIR /src

# Copy project files
COPY ["Domain/Domain.csproj", "Domain/"]
COPY ["Application/Application.csproj", "Application/"]
COPY ["Infrastructure/Infrastructure.csproj", "Infrastructure/"]
COPY ["WebApi/WebApi.csproj", "WebApi/"]

# Restore dependencies
RUN dotnet restore "WebApi/WebApi.csproj"

# Copy remaining source code
COPY . .

# Publish Web API
WORKDIR /src/WebApi

RUN dotnet publish "WebApi.csproj" \
    -c Release \
    -o /app/publish \
    --no-restore

# =====================================
# STAGE 2: FINAL RUNTIME
# =====================================
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "WebApi.dll"]
