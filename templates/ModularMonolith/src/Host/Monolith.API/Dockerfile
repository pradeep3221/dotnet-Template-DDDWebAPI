FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["Host/Monolith.API/Monolith.API.csproj", "Host/Monolith.API/"]
RUN dotnet restore "Host/Monolith.API/Monolith.API.csproj"
COPY . .
WORKDIR "/src/Host/Monolith.API"
RUN dotnet build "Monolith.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Monolith.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Monolith.API.dll"]
