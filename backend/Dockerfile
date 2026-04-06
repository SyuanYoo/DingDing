FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src
COPY ["src/DingDing.API/DingDing.API.csproj", "src/DingDing.API/"]
COPY ["src/DingDing.Application/DingDing.Application.csproj", "src/DingDing.Application/"]
COPY ["src/DingDing.Domain/DingDing.Domain.csproj", "src/DingDing.Domain/"]
COPY ["src/DingDing.Infrastructure/DingDing.Infrastructure.csproj", "src/DingDing.Infrastructure/"]
RUN dotnet restore "src/DingDing.API/DingDing.API.csproj"
COPY . .
WORKDIR "/src/src/DingDing.API"
RUN dotnet build "DingDing.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "DingDing.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DingDing.API.dll"]
