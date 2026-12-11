# Piso Hospitalario · Interfaz (Angular)

Pantallas del módulo de Piso Hospitalario (PH). Usan la API de Piso en `http://localhost:5106`.

## Requisitos

- Node.js 20.19 o más nuevo (`node -v`).
- La API de Piso prendida en el puerto 5106.

## Correr

```powershell
cd web
npm install
npm start
```

Abre `http://localhost:4200`. Las llamadas a `/api` se mandan a la API de Piso con `proxy.conf.json`, así que no hace falta CORS.

## Pantallas

| Ruta | Pantalla | Casos de uso |
|---|---|---|
| `/login` | Iniciar sesión | 1 |
| `/tablero` | Tablero de la planta y ocupación | 50, 52 |
| `/camas` | Mapa de camas, estados y habitaciones | 4, 7, 8 |
| `/solicitudes` | Solicitudes de cama: asignar, rechazar, ingresar | 2, 3, 5 |
| `/pacientes` | Censo de pacientes hospitalizados | 51 |
| `/pacientes/:folio/historial` | Notas de evolución y diagnósticos | 10 |
| `/pacientes/:folio/indicaciones` | Indicaciones médicas y procedimientos | 11, 12, 32 |
| `/pacientes/:folio/signos` | Signos vitales, gráfica y alertas | 13, 14, 15 |
| `/pacientes/:folio/medicamentos` | Prescripción y aplicación | 18, 22, 23 |
| `/pacientes/:folio/cuidados` | Dieta, tolerancia, cuidados, riesgo, valoración postoperatoria | 25 a 31 |
| `/pacientes/:folio/pedidos-modulos` | Farmacia, Imagenología, Banco de Sangre, Quirófano, Trabajo Social | 19, 20, 24, 35 a 41 |
| `/pacientes/:folio/egreso` | Traslado, enfermera, alta, resumen, cita, Expediente, defunción | 6, 9, 45 a 49 |
| `/medicacion` | Horario de medicación del piso | 21, 22, 23 |
| `/agenda` | Agenda médica y horario del médico | 44, 53 a 57 |
| `/pedidos` | Insumos y fallas a Almacén, seguimiento de pedidos | 33, 34, 42, 43 |
| `/turnos` | Entrega y recepción de turno | 16, 17 |

## Estructura

```
src/app/core      Servicios (API, sesión, avisos), modelos y catálogos
src/app/shared    Componentes que se usan en varias pantallas
src/app/pages     Una carpeta por ruta: <ruta>.component.ts / .html
```
