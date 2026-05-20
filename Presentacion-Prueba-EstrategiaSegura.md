# Sistema de Reservas — Sedes Recreativas y Apartamentos
### Prueba Tecnica — Estrategia Segura

---

## Tabla de contenido

1. [Descripcion general](#1-descripcion-general)
2. [Stack tecnologico](#2-stack-tecnologico)
3. [Arquitectura del proyecto](#3-arquitectura-del-proyecto)
4. [Estructura de carpetas](#4-estructura-de-carpetas)
5. [Modelo de base de datos](#5-modelo-de-base-de-datos)
6. [Scripts SQL](#6-scripts-sql)
7. [Procedimientos almacenados](#7-procedimientos-almacenados)
8. [Funcionalidades implementadas](#8-funcionalidades-implementadas)
9. [Credenciales y acceso](#9-credenciales-y-acceso)
10. [Instrucciones para ejecutar](#10-instrucciones-para-ejecutar)
11. [Configuracion SMTP opcional](#11-configuracion-smtp-opcional)
12. [Notas tecnicas relevantes](#12-notas-tecnicas-relevantes)

---

## 1. Descripcion general

Sistema web que permite a los asociados de la organizacion consultar la disponibilidad de sedes recreativas y apartamentos, ver tarifas segun temporada y numero de personas, realizar reservas en linea y consultar su historial de reservas.

El administrador puede gestionar sedes y alojamientos, y revisar o cancelar cualquier reserva del sistema.

**Actores del sistema:**

| Actor | Capacidades |
|---|---|
| Usuario anonimo | Ver listado de sedes |
| Usuario autenticado | Consultar disponibilidad, crear y cancelar sus propias reservas, actualizar perfil |
| Administrador | Todo lo anterior + CRUD completo de sedes y alojamientos, ver y cancelar todas las reservas |

---

## 2. Stack tecnologico

| Tecnologia | Version | Rol |
|---|---|---|
| C# / .NET | 10 | Plataforma base |
| ASP.NET Core MVC | 10 | Framework web, controladores y vistas Razor |
| Entity Framework Core | 10 | ORM, migraciones automaticas, mapeo objeto-relacional |
| SQL Server (azure-sql-edge) | 2019 | Motor de base de datos relacional |
| ASP.NET Core Identity | 10 | Autenticacion, autorizacion por roles, hash de contrasenas |
| MailKit | 4.x | Envio de correos SMTP para recuperacion de contrasena |
| Bootstrap | 5.3 | Estilos y componentes de interfaz |
| jQuery Validation | 3.7 | Validacion del lado del cliente |
| Docker | - | Contenedor para SQL Server en entorno de desarrollo |

> **Sobre azure-sql-edge:** es la imagen oficial de Microsoft para SQL Server en arquitecturas ARM64 (Mac M-series). Internamente corre el mismo motor T-SQL de SQL Server 2019. En un servidor Windows o Linux x86 se usaria `mcr.microsoft.com/mssql/server` sin cambios en el codigo ni en el esquema.

---

## 3. Arquitectura del proyecto

El sistema implementa una **arquitectura N-Tier (programacion en capas)** con cuatro proyectos independientes organizados por responsabilidad:

```
SistemaReservas.slnx
├── SistemaReservas.Domain      — Capa de Dominio
├── SistemaReservas.Data        — Capa de Datos
├── SistemaReservas.Services    — Capa de Servicios / Logica de Negocio
└── SistemaReservas.Web         — Capa de Presentacion (MVC)
```

**Flujo de dependencias (estrictamente unidireccional):**

```
Web → Services → Domain ← Data
```

- **Web** solo conoce interfaces de Services. Nunca toca Entity Framework ni repositorios directamente.
- **Services** solo conoce interfaces de Domain. No referencia Entity Framework ni Identity.
- **Data** implementa las interfaces definidas en Domain.
- **Domain** no tiene dependencias externas. Es el nucleo puro del sistema.

Este diseno garantiza **alta cohesion** (cada capa tiene una unica responsabilidad) y **bajo acoplamiento** (las capas se comunican a traves de interfaces, no implementaciones concretas). Si manana se cambia Entity Framework por otro ORM, solo cambia la capa Data; el resto del sistema no se toca.

---

## 4. Estructura de carpetas

```
/
├── src/
│   ├── SistemaReservas.Domain/
│   │   ├── Entities/           Clases de negocio (Sede, Alojamiento, Reserva,
│   │   │                       DetalleReserva, Tarifa, Temporada, Habitacion)
│   │   ├── Enums/              TipoSede, TipoAlojamiento, TipoTemporada, EstadoReserva
│   │   └── Interfaces/         ISedeRepository, IAlojamientoRepository,
│   │                           IReservaRepository, ITarifaRepository, IUnitOfWork
│   │
│   ├── SistemaReservas.Data/
│   │   ├── Context/            AppDbContext — DbContext principal
│   │   ├── Identity/           ApplicationUser (extiende IdentityUser con campos
│   │   │                       adicionales: NombreCompleto, NumeroDocumento,
│   │   │                       FechaNacimiento, Celular, Direccion, etc.)
│   │   │                       AppUserClaimsPrincipalFactory
│   │   ├── Configurations/     Fluent API por entidad (restricciones, indices,
│   │   │                       relaciones, tipos de columna)
│   │   ├── Repositories/       Implementaciones de repositorios +
│   │   │                       clase base generica Repository<T>
│   │   ├── UnitOfWork.cs       Coordina todos los repositorios, expone CommitAsync()
│   │   └── Migrations/         Migracion unica InitialCreate — genera todo el esquema
│   │
│   ├── SistemaReservas.Services/
│   │   ├── DTOs/               AlojamientoDto, AlojamientoFormDto, SedeDto,
│   │   │                       ReservaDto, DisponibilidadResultDto, TarifaDto...
│   │   ├── Interfaces/         ISedeService, IAlojamientoService, IDisponibilidadService,
│   │   │                       ITarifaService, IReservaService, IEmailService
│   │   └── Implementations/    SedeService, AlojamientoService, DisponibilidadService,
│   │                           TarifaService, ReservaService, EmailService
│   │
│   └── SistemaReservas.Web/
│       ├── Controllers/        HomeController, AccountController, SedeController,
│       │                       AlojamientoController, DisponibilidadController,
│       │                       ReservaController
│       ├── Views/              Vistas Razor organizadas por controlador
│       ├── ViewModels/         Modelos especificos para formularios complejos
│       │                       (login, registro, creacion de reserva)
│       ├── wwwroot/            CSS, JS, librerias estaticas (Bootstrap, jQuery)
│       ├── appsettings.json    Cadena de conexion y configuracion SMTP
│       └── Program.cs          Configuracion de DI, Identity, cookies,
│                               migraciones automaticas y seed del admin
│
└── database/
    ├── scripts/
    │   ├── 01_CreateTables.sql         Script de referencia para crear tablas manualmente
    │   ├── 02_StoredProcedures.sql     Los 4 procedimientos almacenados del sistema
    │   └── 03_SeedData.sql             Datos iniciales: sedes, alojamientos, temporadas y tarifas
    └── SistemaReservas_Entrega.sql     Script unico de entrega (SPs + seed data combinados)
```

---

## 5. Modelo de base de datos

La base de datos `SistemaReservas` es creada y mantenida por EF Core mediante migraciones. La migracion `InitialCreate` genera todo el esquema al ejecutar `dotnet run` por primera vez.

### Diagrama de relaciones

```
AspNetUsers (Identity)
     │
     │ 1:N (FK UserId — Restrict)
     ▼
  Reservas ──────────── Sedes (FK SedeId — Restrict)
     │                    │
     │ 1:N (Cascade)      │ 1:N (Restrict)
     ▼                    ▼
DetallesReserva       Alojamientos
     │                    │
     │ N:1 (Restrict)     ├── 1:N → Habitaciones  (Cascade)
     └────────────────────┤
                          └── 1:N → Tarifas ──── Temporadas (Restrict)
```

### Tablas del sistema

**Sedes** — Sedes recreativas y edificios de apartamentos

| Columna | Tipo | Descripcion |
|---|---|---|
| Id | INT PK IDENTITY | Identificador unico |
| Nombre | NVARCHAR(100) | Nombre de la sede |
| Descripcion | NVARCHAR(2000) | Descripcion detallada |
| Ubicacion | NVARCHAR(200) | Ciudad o direccion |
| Tipo | INT | 1=SedeRecreativa, 2=Apartamento |
| CapacidadMaxima | INT | Cupo total de la sede |
| ImagenUrl | NVARCHAR(500) NULL | URL de imagen opcional |
| Activa | BIT | Soft delete (0 = desactivada) |

**Alojamientos** — Unidades reservables dentro de cada sede

| Columna | Tipo | Descripcion |
|---|---|---|
| Id | INT PK IDENTITY | Identificador unico |
| SedeId | INT FK | Sede a la que pertenece |
| Numero | NVARCHAR(10) | Numero o identificador del alojamiento |
| Descripcion | NVARCHAR(1000) | Descripcion de camas y amenidades |
| Tipo | INT | 1=UnaHabitacion, 2=DosHabitaciones, 3=Apartamento |
| CapacidadMaxima | INT | Maximo de personas que admite |
| TieneBano / TieneCocineta / TieneTelevision / TieneNevera / TieneTerrazaComedor | BIT | Amenidades disponibles |
| Activo | BIT | Soft delete |

**Temporadas** — Periodos de vigencia para las tarifas

| Columna | Tipo | Descripcion |
|---|---|---|
| Id | INT PK IDENTITY | Identificador unico |
| Nombre | NVARCHAR | Nombre descriptivo (ej: "Alta Temporada 2026") |
| Tipo | INT | 1=BajaTemporada, 2=AltaTemporada, 3=EspecialLunesJueves |
| FechaInicio | DATE | Inicio de vigencia |
| FechaFin | DATE | Fin de vigencia |

**Tarifas** — Precio por noche segun alojamiento, temporada y rango de personas

| Columna | Tipo | Descripcion |
|---|---|---|
| Id | INT PK IDENTITY | Identificador unico |
| AlojamientoId | INT FK | Alojamiento al que aplica |
| TemporadaId | INT FK | Temporada de la tarifa |
| PersonasMinimas | INT | Limite inferior del rango |
| PersonasMaximas | INT | Limite superior del rango |
| ValorNoche | DECIMAL(18,2) | Precio base por noche |
| ValorPersonaAdicional | DECIMAL(18,2) | Costo por persona que supera el maximo |

**Reservas** — Cabecera de cada reserva

| Columna | Tipo | Descripcion |
|---|---|---|
| Id | INT PK IDENTITY | Numero de reserva |
| UserId | NVARCHAR(450) FK | Usuario que realizo la reserva (Identity) |
| SedeId | INT FK | Sede de la reserva |
| FechaReserva | DATETIME2 | Momento exacto de la reserva |
| FechaLlegada | DATE | Fecha de entrada |
| FechaSalida | DATE | Fecha de salida |
| NumeroPersonas | INT | Personas declaradas |
| ServicioLavanderia | BIT | Incluye lavanderia ($18.000) |
| ValorTotal | DECIMAL(18,2) | Total calculado por el SP |
| Estado | INT | 1=Pendiente, 2=Confirmada, 3=Cancelada |
| Observaciones | NVARCHAR(500) NULL | Notas del usuario |

**DetallesReserva** — Un registro por cada alojamiento incluido en la reserva

| Columna | Tipo | Descripcion |
|---|---|---|
| Id | INT PK IDENTITY | Identificador unico |
| ReservaId | INT FK | Reserva padre |
| AlojamientoId | INT FK | Alojamiento incluido |
| ValorNoche | DECIMAL(18,2) | Tarifa aplicada en el momento de reservar |
| NumeroNoches | INT | Noches reservadas |
| Subtotal | DECIMAL(18,2) | ValorNoche x NumeroNoches |

**AspNetUsers** (Identity) — Usuarios del sistema con campos adicionales

Extiende `IdentityUser` con: `NombreCompleto`, `NumeroDocumento`, `FechaNacimiento`, `Celular`, `Departamento`, `Municipio`, `Barrio`, `DireccionResidencia`, `TelefonoResidencia`, `PreguntaSecreta`, `RespuestaSecreta`, `AutorizaCorreo`, `AutorizaCelular`.

### OnDelete configurado

| Relacion | Comportamiento |
|---|---|
| Reserva -> DetallesReserva | Cascade (se borran los detalles al cancelar) |
| Alojamiento -> Tarifas | Cascade (se borran las tarifas del alojamiento) |
| Alojamiento -> Habitaciones | Cascade |
| Sede -> Alojamiento | Restrict (no se puede borrar una sede con alojamientos) |
| Usuario -> Reservas | Restrict (no se puede borrar usuario con reservas) |

---

## 6. Scripts SQL

Todos los scripts estan en la carpeta `database/`. Son idempotentes: verifican si los datos ya existen antes de insertar, por lo que pueden ejecutarse multiples veces sin error ni duplicados.

### `database/scripts/01_CreateTables.sql`
Script de referencia que crea todas las tablas manualmente. **No es necesario ejecutarlo** ya que EF Core crea las mismas tablas automaticamente al hacer `dotnet run`. Se incluye como documentacion de la estructura relacional.

Crea en orden: `Sedes`, `Alojamientos`, `Habitaciones`, `Temporadas`, `Tarifas`, `Reservas`, `DetallesReserva`. Define llaves primarias, llaves foraneas, constraints de validacion (`CHECK`) y valores por defecto.

### `database/scripts/02_StoredProcedures.sql`
Crea o reemplaza los 4 procedimientos almacenados usando `CREATE OR ALTER PROCEDURE` para garantizar idempotencia. Ver detalle completo en la seccion 7.

### `database/scripts/03_SeedData.sql`
Inserta todos los datos iniciales del sistema en este orden:

1. **Sedes** — 8 sedes: Villeta, El Placer, Gonzalo Morante, Tablones, Manguruma, Federman, Edificio Suramericana, Edificio Reina 1.
2. **Alojamientos** — Por cada sede se insertan sus unidades con capacidades y amenidades exactas segun la documentacion de la organizacion.
3. **Temporadas** — 20 registros cubriendo 2024 a 2027: Baja Temporada, Alta Temporada y Especial Lunes-Jueves por cada ano.
4. **Tarifas** — Calculadas automaticamente cruzando alojamientos con todas las temporadas mediante `CROSS JOIN`. Incluye tarifas diferenciadas para sedes recreativas, Reina 1 y Suramericana.

Cada bloque usa `IF NOT EXISTS` o `WHERE NOT EXISTS` para evitar duplicados.

### `database/SistemaReservas_Entrega.sql`
**Script principal de entrega.** Combina el contenido de `02_StoredProcedures.sql` y `03_SeedData.sql` en un unico archivo listo para ejecutar. Este es el script que se carga con `sqlcmd` en el paso 3 de la puesta en marcha.

> **Importante:** este script NO crea tablas. Las tablas las crea exclusivamente EF Core al ejecutar `dotnet run`. El script de entrega asume que las tablas ya existen.

---

## 7. Procedimientos almacenados

### `sp_HabitacionesDisponiblesFechas`
**Parametros:** `@SedeId INT`, `@FechaInicio DATE`, `@FechaFin DATE`

Retorna todos los alojamientos activos de una sede que no tienen ninguna reserva activa solapada con el rango de fechas solicitado.

Logica de solapamiento de intervalos:
```sql
WHERE r.Estado <> 3               -- Excluye canceladas
  AND r.FechaLlegada < @FechaFin  -- La reserva existente empieza antes de que el solicitante salga
  AND r.FechaSalida  > @FechaInicio -- La reserva existente termina despues de que el solicitante llega
```

### `sp_HabitacionesDisponiblesPersonas`
**Parametros:** `@SedeId INT`, `@FechaInicio DATE`, `@FechaFin DATE`, `@NumeroPersonas INT`

Igual que el anterior con un filtro adicional: `CapacidadMaxima >= @NumeroPersonas`. Solo retorna alojamientos con cupo suficiente para el grupo. Es el SP que llama `DisponibilidadService` en la consulta principal.

### `sp_ConsultarTarifas`
**Parametros:** `@SedeId INT`, `@Fecha DATE`, `@NumeroPersonas INT`, `@TipoAlojamiento INT = NULL`

Retorna las tarifas vigentes cruzando `Tarifas` con `Temporadas` activas en `@Fecha`. Calcula automaticamente el costo por personas adicionales:

```
CostoAdicional  = (@NumeroPersonas - PersonasMaximas) * ValorPersonaAdicional
ValorNocheTotal = ValorNoche + CostoAdicional
```

### `sp_CalcularTarifaReserva`
**Parametros:** `@SedeId INT`, `@AlojamientosXml XML`, `@FechaInicio DATE`, `@FechaFin DATE`, `@NumeroPersonas INT`, `@Lavanderia BIT = 0`

Recibe la lista de alojamientos seleccionados como XML: `<ids><id>1</id><id>2</id></ids>`

Calcula el costo total en dos fases y devuelve dos result sets:

**Detalle por alojamiento:**
```
SubtotalAlojamiento = ValorNoche * NumeroNoches
SubtotalAdicionales = PersonasExtras * ValorPersonaAdicional * NumeroNoches
```

**Resumen:**
```
ValorTotal = SUM(SubtotalAlojamiento) + SUM(SubtotalAdicionales) + CostoLavanderia
```
Lavanderia tiene costo fijo de $18.000 si `@Lavanderia = 1`.

---

## 8. Funcionalidades implementadas

### Gestion de sedes (Admin)
- Listado de todas las sedes con estado activo/inactivo
- Ver detalle de una sede con sus alojamientos
- Crear nueva sede
- Editar sede existente
- Desactivar sede (soft delete)

### Gestion de alojamientos (Admin)
- Acceso desde el detalle de la sede
- Crear alojamiento con tipo, capacidad, descripcion y amenidades
- Editar alojamiento existente
- Ver detalle completo de un alojamiento
- Desactivar alojamiento (soft delete)

### Consulta de disponibilidad (Usuario autenticado)
1. El usuario selecciona una sede, ingresa fechas y numero de personas
2. El sistema llama a `sp_HabitacionesDisponiblesPersonas` via EF Core `FromSqlInterpolated`
3. Se muestran los alojamientos disponibles con sus tarifas

### Creacion de reserva (Usuario autenticado)
1. Selecciona uno o varios alojamientos disponibles
2. Activa opcionalmente el servicio de lavanderia
3. **Calcular** llama a `sp_CalcularTarifaReserva` y muestra el valor total
4. **Confirmar** persiste la `Reserva` y sus `DetallesReserva` en una sola transaccion via `UnitOfWork.CommitAsync()`

### Cancelacion de reservas
- **Usuario:** puede cancelar solo sus propias reservas.
- **Administrador:** puede cancelar cualquier reserva del sistema.

### Historial de reservas
- Usuario: ve solo sus propias reservas.
- Administrador: ve todas las reservas del sistema.

### Autenticacion y perfil
- Registro con datos completos del asociado
- Inicio de sesion con username y contrasena
- Actualizacion de perfil
- Recuperacion de contrasena via correo electronico
- Bloqueo de cuenta tras 5 intentos fallidos (10 minutos)

---

## 9. Credenciales y acceso

**URL de la aplicacion:** `http://localhost:5062`

**Administrador por defecto:**

| Campo | Valor |
|---|---|
| Usuario | `admin` |
| Contrasena | `1234` |
| Correo | admin@reservas.com |
| Rol | Admin |

Las credenciales se crean automaticamente al iniciar la app en modo `Development` desde `Program.cs`. La contrasena se almacena hasheada en `AspNetUsers`, nunca en texto plano.

Para crear un usuario normal: registrarse en `/Account/Register`.

---

## 10. Instrucciones para ejecutar

### Requisitos previos
- .NET 10 SDK
- Docker Desktop (corriendo)
- `sqlcmd` — instalable en Mac con `brew install sqlcmd`

### Paso 1 — Levantar SQL Server en Docker

**Primera vez:**
```bash
docker run -e "ACCEPT_EULA=1" \
           -e "MSSQL_SA_PASSWORD=ReservasApp@2024" \
           -p 1433:1433 \
           --name sqlserver \
           -d mcr.microsoft.com/azure-sql-edge
```

**Veces siguientes:**
```bash
docker start sqlserver
```

### Paso 2 — Ejecutar la aplicacion

```bash
cd src/SistemaReservas.Web
dotnet run
```

Al iniciar, la app crea la base de datos, todas las tablas, el rol Admin y el usuario administrador automaticamente.

### Paso 3 — Cargar SPs y datos iniciales

En otra terminal, con la app ya corriendo:

```bash
GODEBUG=x509negativeserial=1 sqlcmd \
  -S localhost,1433 -U sa -P "ReservasApp@2024" \
  --trust-server-certificate \
  -i database/SistemaReservas_Entrega.sql
```

### Paso 4 — Abrir en el navegador

```
http://localhost:5062
```

### Matar la app si esta corriendo

```bash
kill -9 $(lsof -ti :5062)
```

---

## 11. Configuracion SMTP opcional

Editar `src/SistemaReservas.Web/appsettings.json`:

```json
"Email": {
  "Host": "smtp.gmail.com",
  "Puerto": "587",
  "De": "noreply@sistemareservas.com",
  "Usuario": "TU_CORREO@gmail.com",
  "Clave": "TU_APP_PASSWORD"
}
```

`Clave` debe ser una App Password de Gmail:
> Google Account → Seguridad → Verificacion en dos pasos → Contrasenas de aplicaciones

Si no se configura, el sistema funciona con normalidad; solo la recuperacion de contrasena quedara inactiva.

---

## 12. Notas tecnicas relevantes

### Por que EF Core crea las tablas y no el script SQL
Las tablas las crea la migracion `InitialCreate` de EF Core al ejecutar `dotnet run`. El script `01_CreateTables.sql` existe como documentacion de referencia. El flujo correcto siempre es: `dotnet run` primero, luego el script de entrega.

### Patron Repository + Unit of Work
Cada repositorio encapsula las queries de su entidad. El `UnitOfWork` coordina todos los repositorios y expone un unico `CommitAsync()` que llama a `SaveChangesAsync()`. Garantiza que todas las operaciones de una transaccion se persistan juntas o no se persistan en absoluto.

### DTOs como barrera entre capas
Los servicios trabajan exclusivamente con DTOs, no con entidades de dominio. Se usan dos DTOs distintos para alojamientos: `AlojamientoDto` (disponibilidad/lectura) y `AlojamientoFormDto` (CRUD de administracion), separando correctamente las dos responsabilidades.

### Soft delete
Sede (`Activa`) y Alojamiento (`Activo`) implementan soft delete. Los registros desactivados no se borran fisicamente, preservando el historial de reservas. Los alojamientos inactivos son excluidos automaticamente por los SPs (`WHERE a.Activo = 1`).

### Tarifa historica en DetallesReserva
`ValorNoche` en `DetallesReserva` guarda el precio en el momento de la reserva. Si las tarifas cambian en el futuro, las reservas anteriores conservan el valor original con el que fueron confirmadas.

### Temporadas cubiertas hasta 2027
El seed data incluye temporadas de 2024 a 2027, garantizando que el sistema muestre tarifas correctas sin necesidad de re-ejecutar el script de datos en ese rango.
