# API de Piso Hospitalario (.NET 10). Se usa desde docker-compose.yml:
#   docker compose up -d --build
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS compilar
WORKDIR /src
COPY src/PisoHospitalario.Domain/PisoHospitalario.Domain.csproj src/PisoHospitalario.Domain/
COPY src/PisoHospitalario.Application/PisoHospitalario.Application.csproj src/PisoHospitalario.Application/
COPY src/PisoHospitalario.Infrastructure/PisoHospitalario.Infrastructure.csproj src/PisoHospitalario.Infrastructure/
COPY src/PisoHospitalario.API/PisoHospitalario.API.csproj src/PisoHospitalario.API/
RUN dotnet restore src/PisoHospitalario.API/PisoHospitalario.API.csproj
COPY src/ src/
RUN dotnet publish src/PisoHospitalario.API/PisoHospitalario.API.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=compilar /app .
ENV Urls=http://+:5106
EXPOSE 5106
USER $APP_UID
ENTRYPOINT ["dotnet", "PisoHospitalario.API.dll"]
