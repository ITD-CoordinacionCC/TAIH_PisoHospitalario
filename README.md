# TAIH_PisoHospitalario (código `PH`)

Módulo de Piso Hospitalario del Sistema Hospitalario. API en .NET 10 con arquitectura **CQRS + MediatR**, base principal y **réplica de lectura** en SQL Server, y pruebas con **EF Core InMemory**.

- Puerto: `http://localhost:5106` (sin https)
- Swagger: `http://localhost:5106/swagger`

## Estructura

```
PisoHospitalario.slnx
├─ src/
│  ├─ PisoHospitalario.API             Controladores: reciben { data: { type, attributes } } y llaman a MediatR
│  ├─ PisoHospitalario.Application     Un comando o consulta por caso de uso (CasosDeUso/...)
│  ├─ PisoHospitalario.Domain          Entidades, catálogos y reglas (signos vitales, riesgo)
│  └─ PisoHospitalario.Infrastructure  EF Core (escritura y lectura), folios, llamadas a otros módulos
├─ tests/PisoHospitalario.Tests        Pruebas con EF Core InMemory
└─ database/                           Scripts SQL: tablas y réplica
```

## CQRS con MediatR

- **Comandos** (`...Command`): cambian datos y usan la base principal `hospital_piso` (`IPisoEscritura`).
- **Consultas** (`...Query`): solo leen y usan la réplica `hospital_piso_lectura` (`IPisoLectura`, sin seguimiento de cambios; si alguien intenta guardar, falla).
- El controlador no tiene lógica: `mediator.Send(comando)`.

## Cómo correrlo

### Opción rápida, sin SQL Server (para probar)

```powershell
cd src/PisoHospitalario.API
$env:BaseDatos__Proveedor="InMemory"; dotnet run
```

Crea 6 habitaciones (201 a 206) con camas A y B. Los datos se borran al cerrar.

### Con SQL Server

1. Instala **SQL Server Developer** (la Express no permite la réplica) y enciende el **Agente SQL Server**.
2. Revisa las cadenas de conexión en `src/PisoHospitalario.API/appsettings.json`:
   - `Principal` → `hospital_piso`
   - `Lectura` → `hospital_piso_lectura`
3. Crea las tablas: corre `dotnet run` en modo Development (aplica la migración y carga camas de ejemplo), o ejecuta `database/01_crear_tablas.sql` en `hospital_piso`.
4. Configura la réplica (siguiente sección).

En `appsettings.Development.json` las dos cadenas apuntan a `hospital_piso`, para poder trabajar antes de tener la réplica.

## Con Docker (para otros módulos)

Levanta SQL Server, la API y la interfaz sin instalar nada más que Docker:

```powershell
copy .env.example .env        # pon una contraseña en PISO_SQL_PASSWORD
docker compose up -d --build
```

| Qué | Dónde |
|---|---|
| API y Swagger | http://localhost:5106/swagger |
| Interfaz | http://localhost:4200 |
| SQL Server (solo esta máquina) | `localhost,14336`, usuario `sa` |

- Al arrancar se crea la base `hospital_piso` con las migraciones y se cargan las camas de prueba
  (habitaciones 201 a 206, camas A y B). Para empezar de cero: `docker compose down -v`.
- SQL Server Express no permite réplica, así que en Docker la lectura usa la misma base.
- Todas las variables están en `.env.example`: puertos, Seguridad (`PISO_SEGURIDAD_URL`,
  `PISO_AUTENTICACION`), cuenta de servicio (`PISO_CUENTA_MODO`, `PISO_CLIENT_SECRET`) y la URL y el
  modo (`Simulado` o `Http`) de cada módulo que consume Piso.
- Desde un contenedor de otro módulo, Piso está en `http://host.docker.internal:5106`.

## Réplica de lectura (requisito 2)

Replicación transaccional de SQL Server: cada cambio en `hospital_piso` se copia solo a `hospital_piso_lectura`.

**Con script:** abre `database/02_replica_lectura.sql` en SSMS (conectado con el nombre real del servidor, no `localhost`) y ejecútalo.

**Con el asistente de SSMS:**
1. Clic derecho en **Replicación → Configurar distribución** → el mismo servidor como distribuidor.
2. **Replicación → Publicaciones locales → Nueva publicación** → base `hospital_piso` → **Publicación transaccional** → marca todas las tablas → crear instantánea inmediatamente → nombre `PisoLectura`.
3. Clic derecho en la publicación → **Nuevas suscripciones** → mismo servidor → base nueva `hospital_piso_lectura` → suscripción de inserción (push) → inicializar inmediatamente.
4. Prueba: inserta en `hospital_piso` y en unos segundos aparece en `hospital_piso_lectura`.

## Interfaz (Angular)

La carpeta `web/` tiene las pantallas del módulo, hechas en Angular. Con la API prendida:

```powershell
cd web
npm install
npm start
```

Se abre en `http://localhost:4200`. Ver `web/README.md`.

## Llamadas a otros módulos

Cada módulo se configura en `appsettings.json → Modulos` con `Modo`:

- `Simulado`: responde con los JSON de ejemplo acordados (para trabajar sin el otro módulo).
- `Http`: llama de verdad a `UrlBase`.

Si el otro módulo no responde en 5 segundos (o regresa 5xx o 429), el pedido se guarda **PENDIENTE** y el caso de uso sigue. Se reenvía con `POST /api/solicitudes-externas/reintentos`. Para conocer el estado de un pedido: `POST /api/solicitudes-externas/{folio}/actualizacion` ("el que pide, pregunta").

## Tokens

- `Autenticacion:Habilitada = false`: entra sin token (prueba de integración). El encabezado opcional `X-Personal-Uuid` dice quién hace la acción.
- `Habilitada = true`, `Modo = Jwks`: valida RS256 con la llave pública de Seguridad (`UrlJwks`).
- `Habilitada = true`, `Modo = Simetrica`: valida HS256 con `Llave` (por variable de entorno, nunca en el repositorio).
- Roles: `HOS_MEDICO`, `HOS_ENFERMERO`, `HOS_JEFE_PISO`, `HOS_ADMIN` y `SERVICIO` (claim `rol`), como en el catálogo de Seguridad.
- Token de servicio para llamar a otros: `CuentaServicio:Modo = Seguridad` lo pide a Seguridad; `Ninguno` no manda token.

## Endpoints

### Los que usan otros módulos

| Id | Ruta | Caso de uso |
|---|---|---|
| PH-1 | `POST /api/reservas-cama` | CU 2 |
| PH-2 | `GET /api/reservas-cama/{folioReserva}` | CU 2, 3, 5 |
| PH-3 | `GET /api/camas?estado=LIBRE` | CU 4 |
| PH-4 | `GET /api/hospitalizaciones?pacienteUuid=&fecha=` | CU 51 |
| PH-5 | `POST /api/ingresos-postoperatorios` | CU 3 |

### Casos de uso de Piso

| CU | Ruta |
|---|---|
| 2 | `GET /api/reservas-cama?estado=` · `POST /api/reservas-cama/{folio}/rechazo` |
| 3 | `POST /api/reservas-cama/{folio}/ingreso` |
| 5 | `POST /api/reservas-cama/{folio}/asignacion` |
| 6 | `POST /api/hospitalizaciones/{folio}/traslados` |
| 7 | `PUT /api/camas/{cama}/estado` |
| 8 | `POST /api/habitaciones` · `DELETE /api/camas/{cama}` |
| 9 | `POST /api/hospitalizaciones/{folio}/asignaciones-enfermeria` · `GET /api/catalogos-externos/enfermeras` |
| 10 | `POST`/`GET /api/hospitalizaciones/{folio}/historial` |
| 11 | `POST`/`GET /api/hospitalizaciones/{folio}/indicaciones` |
| 12 | `PUT /api/indicaciones/{id}` |
| 13, 15 | `POST /api/hospitalizaciones/{folio}/signos-vitales` (la respuesta trae las alertas) |
| 14 | `GET /api/hospitalizaciones/{folio}/signos-vitales` |
| 16, 17 | `POST /api/entregas-turno` · `POST /api/entregas-turno/{id}/recepcion` · `GET /api/entregas-turno?fecha=` |
| 18 | `POST`/`GET /api/hospitalizaciones/{folio}/prescripciones` · `GET /api/catalogos-externos/medicamentos?buscar=` · `/existencias?claveMedicamento=` |
| 19 | `POST /api/hospitalizaciones/{folio}/solicitudes-medicamento` (Farmacia) |
| 20, 34, 36, 38, 43 | `POST /api/solicitudes-externas/{folio}/actualizacion` |
| 21 | `GET /api/horario-medicacion?desde=&hasta=` |
| 22, 23 | `POST /api/prescripciones/{id}/administraciones` |
| 24 | `POST /api/hospitalizaciones/{folio}/solicitudes-cirugia` · `GET /api/catalogos-externos/procedimientos` |
| 25 | `POST /api/hospitalizaciones/{folio}/valoraciones-postoperatorias` |
| 26, 27 | `POST`/`GET /api/hospitalizaciones/{folio}/dietas` · `POST /api/dietas/{id}/suspension` |
| 28 | `POST /api/hospitalizaciones/{folio}/consumos-alimento` |
| 29, 30 | `POST /api/hospitalizaciones/{folio}/cuidados` |
| 31 | `POST /api/hospitalizaciones/{folio}/evaluaciones-riesgo` |
| 32 | `POST /api/hospitalizaciones/{folio}/procedimientos` · `POST /api/procedimientos/{id}/realizado` |
| 33 | `POST /api/solicitudes-insumos` · `GET /api/catalogos-externos/insumos?q=` |
| 35 | `POST /api/hospitalizaciones/{folio}/solicitudes-estudio` |
| 37 | `POST /api/hospitalizaciones/{folio}/solicitudes-sangre` · `GET /api/catalogos-externos/disponibilidad-sangre` |
| 39 | `POST /api/hospitalizaciones/{folio}/transfusiones` · `GET /api/catalogos-externos/entregas-sangre/{folioEntrega}` |
| 40 | `POST /api/hospitalizaciones/{folio}/reacciones-transfusionales` |
| 41 | `POST /api/hospitalizaciones/{folio}/solicitudes-trabajo-social` |
| 42 | `POST /api/reportes-falla` |
| 44 | `GET /api/agenda?fecha=` (agenda del piso) |
| 45 | `POST /api/hospitalizaciones/{folio}/alta` (avisa a Trabajo Social) |
| 46 | `POST /api/hospitalizaciones/{folio}/resumen-alta` |
| 47 | `POST /api/hospitalizaciones/{folio}/citas-seguimiento` |
| 48 | `POST /api/hospitalizaciones/{folio}/documentos-expediente` |
| 49 | `POST /api/hospitalizaciones/{folio}/defuncion` (avisa a Trabajo Social) |
| 50 | `GET /api/reportes/tablero` |
| 51 | `GET /api/hospitalizaciones?fecha=` |
| 52 | `GET /api/reportes/ocupacion` |
| 53 | `POST /api/horarios-medico` |
| 54 | `POST /api/hospitalizaciones/{folio}/agenda` (valida que no se empalme y que caiga en el horario del médico) |
| 55 | `GET /api/agenda/medicos/{medicoUuid}?fecha=` |
| 56 | `PUT /api/agenda/{id}` (REPROGRAMAR o CANCELAR, con motivo) |
| 57 | `POST /api/agenda/{id}/realizado` |

## Pruebas

```powershell
dotnet test
```

Usan EF Core InMemory con datos semilla y el mismo modelo que SQL Server, porque GitHub Actions no tiene la base real.

## Pendientes con otros módulos

Lo que todavía no está acordado se queda en modo `Simulado`.
