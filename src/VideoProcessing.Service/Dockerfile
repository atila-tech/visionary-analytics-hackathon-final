FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app

# Install FFmpeg
RUN apt-get update && apt-get install -y ffmpeg && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["VideoProcessing.Service/VideoProcessing.Service.csproj", "VideoProcessing.Service/"]
COPY ["Shared.Models/Shared.Models.csproj", "Shared.Models/"]
RUN dotnet restore "VideoProcessing.Service/VideoProcessing.Service.csproj"
COPY . .
WORKDIR "/src/VideoProcessing.Service"
RUN dotnet build "VideoProcessing.Service.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "VideoProcessing.Service.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "VideoProcessing.Service.dll"]

