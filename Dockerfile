
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files
COPY ["IPTV_API/IPTV_API.csproj", "IPTV_API/"]
COPY ["IPTV_Business/IPTV_Business.csproj", "IPTV_Business/"]
COPY ["IPTV_Core/IPTV_Core.csproj", "IPTV_Core/"]
COPY ["IPTV_DataAccess/IPTV_DataAccess.csproj", "IPTV_DataAccess/"]
COPY ["IPTV_Entities/IPTV_Entities.csproj", "IPTV_Entities/"]

# Restore dependencies
RUN dotnet restore "IPTV_API/IPTV_API.csproj"

# Copy source code
COPY . .

# Publish API
WORKDIR /src/IPTV_API
RUN dotnet publish "IPTV_API.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://0.0.0.0:10000

EXPOSE 10000

ENTRYPOINT ["dotnet", "IPTV_API.dll"]
