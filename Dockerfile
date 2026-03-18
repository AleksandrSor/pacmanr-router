#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:8.0-bookworm-slim AS base
WORKDIR /app
EXPOSE 5000

FROM mcr.microsoft.com/dotnet/sdk:8.0-bookworm-slim AS build
WORKDIR /src
COPY . .
RUN dotnet restore "PacmanR.Router.Service/PacmanR.Router.Service.csproj"

WORKDIR "/src/PacmanR.Router.Service"
RUN dotnet build "PacmanR.Router.Service.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "PacmanR.Router.Service.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "PacmanR.Router.Service.dll"]