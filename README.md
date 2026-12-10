# TAIH_PisoHospitalario (código `PH`)

Módulo de Piso Hospitalario del Sistema Hospitalario. API en .NET 10 con CQRS + MediatR.

```
src/PisoHospitalario.API             Controladores (MediatR)
src/PisoHospitalario.Application     Comandos y consultas por caso de uso
src/PisoHospitalario.Domain          Entidades, catálogos y reglas
src/PisoHospitalario.Infrastructure  Base de datos (escritura y réplica de lectura) y llamadas a otros módulos
tests/PisoHospitalario.Tests         Pruebas con EF Core InMemory
```

Puerto: `http://localhost:5106`.
