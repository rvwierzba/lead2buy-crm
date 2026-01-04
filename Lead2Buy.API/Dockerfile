FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app

# instala cliente psql para o start.sh poder rodar ALTER USER
RUN apt-get update && apt-get install -y postgresql-client && rm -rf /var/lib/apt/lists/*

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copia apenas o csproj primeiro (boa prática para cache)
COPY Lead2Buy.API/Lead2Buy.API.csproj Lead2Buy.API/

RUN dotnet restore Lead2Buy.API/Lead2Buy.API.csproj

# Agora copia TODO o código da API
COPY Lead2Buy.API/ Lead2Buy.API/

WORKDIR /src/Lead2Buy.API
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
COPY start.sh .
RUN chmod +x start.sh

ENTRYPOINT ["./start.sh"]
