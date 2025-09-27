FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["ResultQuery.API/ResultQuery.API.csproj", "ResultQuery.API/"]
COPY ["Shared.Models/Shared.Models.csproj", "Shared.Models/"]
RUN dotnet restore "ResultQuery.API/ResultQuery.API.csproj"
COPY . .
WORKDIR "/src/ResultQuery.API"
RUN dotnet build "ResultQuery.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ResultQuery.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ResultQuery.API.dll"]

