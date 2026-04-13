FROM mcr.microsoft.com/dotnet/aspnet:10.0-preview AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0-preview AS build
WORKDIR /src

# Copy project files and restore
COPY src/GoatLab.Shared/GoatLab.Shared.csproj GoatLab.Shared/
COPY src/GoatLab.Client/GoatLab.Client.csproj GoatLab.Client/
COPY src/GoatLab.Server/GoatLab.Server.csproj GoatLab.Server/
RUN dotnet restore GoatLab.Server/GoatLab.Server.csproj

# Copy everything and build
COPY src/ .
RUN dotnet publish GoatLab.Server/GoatLab.Server.csproj -c Release -o /app/publish --no-restore

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .

# Create data and media directories
RUN mkdir -p /app/data /app/media

ENV ASPNETCORE_URLS=http://+:8080
ENV DatabasePath=/app/data/goatlab.db

ENTRYPOINT ["dotnet", "GoatLab.Server.dll"]
