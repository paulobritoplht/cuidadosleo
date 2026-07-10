# Use the official .NET 8 SDK image for build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /source

# Copia o projeto (contexto = raiz do repo, via GitHub Action)
# Estrutura: cuidadosleo/CuidadosLeo/CuidadosLeo.csproj
COPY CuidadosLeo/ ./

# Restore e publish do projeto principal
RUN dotnet restore CuidadosLeo.csproj
RUN dotnet publish CuidadosLeo.csproj -c Release -o /app/publish /p:UseAppHost=false

# Use the official ASP.NET Core 8 runtime image for the final stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Install timezone data
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends tzdata \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

# Expose port 5000 (HTTP only for Docker)
EXPOSE 5000
ENV ASPNETCORE_URLS=http://+:5000
ENV TZ=America/Sao_Paulo

ENTRYPOINT ["dotnet", "CuidadosLeo.dll"]
