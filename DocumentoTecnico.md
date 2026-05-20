# Documento Técnico — Sistema de Reservas
## Sedes Recreativas y Apartamentos

---

## 1. Análisis de la funcionalidad

El sistema permite a los asociados de la organización consultar la disponibilidad de sedes recreativas y apartamentos, ver las tarifas según temporada y número de personas, realizar reservas en línea y consultar su historial. El administrador puede gestionar sedes y alojamientos, y revisar todas las reservas del sistema.

**Actores identificados:**

| Actor | Capacidades |
|---|---|
| Usuario anónimo | Ver listado de sedes |
| Usuario autenticado | Consultar disponibilidad, crear y cancelar reservas propias, actualizar perfil |
| Administrador | Todo lo anterior + CRUD de sedes y alojamientos, ver y cancelar todas las reservas |

---

## 2. Arquitectura del proyecto

La solución implementa una **arquitectura N-Tier (programación en capas)** con cuatro proyectos independientes organizados por responsabilidad:

```
SistemaReservas.slnx
├── SistemaReservas.Domain      — Capa de Dominio
├── SistemaReservas.Data        — Capa de Datos
├── SistemaReservas.Services    — Capa de Servicios / Lógica de Negocio
└── SistemaReservas.Web         — Capa de Presentación (MVC)
```

**Flujo de dependencias (unidireccional):**

```
Web → Services → Domain ← Data
```

- La capa Web solo conoce interfaces de Services.
- La capa Services solo conoce interfaces de Domain (no referencia Entity Framework directamente).
- La capa Data implementa las interfaces de Domain.
- Domain no depende de ninguna capa externa.

Este diseño garantiza **alta cohesión** (cada capa tiene una única responsabilidad) y **bajo acoplamiento** (las capas se comunican a través de interfaces, no implementaciones concretas).

---

## 3. Estructura de capas

### 3.1 SistemaReservas.Domain

Núcleo de la aplicación. No tiene dependencias externas.

| Elemento | Descripción |
|---|---|
| `Entities/` | Clases de negocio: `Sede`, `Alojamiento`, `Reserva`, `DetalleReserva`, `Tarifa`, `Temporada` |
| `Enums/` | `TipoSede`, `TipoAlojamiento`, `TipoTemporada`, `EstadoReserva` |
| `Interfaces/` | Contratos de repositorios (`ISedeRepository`, `IAlojamientoRepository`, `IReservaRepository`, `ITarifaRepository`) e `IUnitOfWork` |

### 3.2 SistemaReservas.Data

Implementa el acceso a datos con Entity Framework Core 10.

| Elemento | Descripción |
|---|---|
| `Context/AppDbContext` | DbContext principal con configuración de entidades |
| `Identity/` | `ApplicationUser` (extiende IdentityUser con campos adicionales), `AppUserClaimsPrincipalFactory` |
| `Configurations/` | Configuraciones Fluent API para cada entidad (restricciones, índices, relaciones) |
| `Repositories/` | Implementaciones de repositorios + clase base genérica `Repository<T>` |
| `UnitOfWork` | Coordina todos los repositorios y expone `CommitAsync()` |
| `Migrations/` | Migración única `InitialCreate` que genera todo el esquema |

**Patrón Repository + Unit of Work:** cada repositorio encapsula las queries de su entidad. El `UnitOfWork` garantiza que todas las operaciones de una transacción se persisten juntas con un único `SaveChangesAsync()`.

### 3.3 SistemaReservas.Services

Contiene toda la lógica de negocio. No referencia Entity Framework ni Identity.

| Servicio | Responsabilidad |
|---|---|
| `SedeService` | CRUD de sedes |
| `AlojamientoService` | CRUD de alojamientos |
| `DisponibilidadService` | Consulta de disponibilidad usando los SPs, enriquecida con tarifas |
| `TarifaService` | Cálculo de tarifa total de una reserva via `sp_CalcularTarifaReserva` |
| `ReservaService` | Creación, cancelación y consulta de reservas |
| `EmailService` | Envío de correos via MailKit (SMTP) |

Cada servicio expone una interfaz (`ISedeService`, `IAlojamientoService`, etc.) que es la única referencia que conoce la capa Web.

Los servicios trabajan exclusivamente con **DTOs** (Data Transfer Objects), no con entidades de dominio, evitando exposición directa del modelo a la presentación.

### 3.4 SistemaReservas.Web

Capa de presentación MVC con Razor Views y Bootstrap 5.

| Elemento | Descripción |
|---|---|
| `Controllers/` | `HomeController`, `AccountController`, `SedeController`, `AlojamientoController`, `DisponibilidadController`, `ReservaController` |
| `Views/` | Vistas Razor organizadas por controlador |
| `ViewModels/` | Modelos específicos para formularios complejos (login, registro, creación de reserva) |
| `Program.cs` | Configuración de DI, Identity, cookies, migraciones automáticas |

---

## 4. Modelo de base de datos relacional

### Diagrama de entidades

```
Sedes (1) ──────────── (N) Alojamientos
                               │
              ┌────────────────┤
              │                │
         (N) Tarifas      (N) DetallesReserva
              │                │
         (N) Temporadas    (N) Reservas ──── AspNetUsers
```

### Tablas principales

**Sedes**

| Campo | Tipo | Descripción |
|---|---|---|
| Id | INT PK | Identificador |
| Nombre | NVARCHAR | Nombre de la sede |
| Descripcion | NVARCHAR | Descripción detallada |
| Ubicacion | NVARCHAR | Ciudad / dirección |
| Tipo | INT | 1=SedeRecreativa, 2=Apartamento |
| CapacidadMaxima | INT | Cupo total de la sede |
| Activa | BIT | Soft delete |

**Alojamientos**

| Campo | Tipo | Descripción |
|---|---|---|
| Id | INT PK | Identificador |
| SedeId | INT FK | Sede a la que pertenece |
| Numero | NVARCHAR | Número/identificador del alojamiento |
| Tipo | INT | 1=UnaHabitacion, 2=DosHabitaciones, 3=Apartamento |
| CapacidadMaxima | INT | Cupo máximo de personas |
| TieneBano / TieneCocineta / ... | BIT | Amenidades disponibles |
| Activo | BIT | Soft delete |

**Temporadas**

| Campo | Tipo | Descripción |
|---|---|---|
| Id | INT PK | Identificador |
| Tipo | INT | 1=BajaTemporada, 2=AltaTemporada, 3=EspecialLunesJueves |
| FechaInicio | DATE | Inicio de vigencia |
| FechaFin | DATE | Fin de vigencia |

**Tarifas**

| Campo | Tipo | Descripción |
|---|---|---|
| Id | INT PK | Identificador |
| AlojamientoId | INT FK | Alojamiento al que aplica |
| TemporadaId | INT FK | Temporada de la tarifa |
| PersonasMinimas | INT | Rango mínimo de personas |
| PersonasMaximas | INT | Rango máximo de personas |
| ValorNoche | DECIMAL | Precio por noche |
| ValorPersonaAdicional | DECIMAL | Costo por persona sobre el máximo |

**Reservas**

| Campo | Tipo | Descripción |
|---|---|---|
| Id | INT PK | Número de reserva |
| UserId | NVARCHAR FK | Usuario que reservó (Identity) |
| SedeId | INT FK | Sede de la reserva |
| FechaLlegada | DATE | Fecha de entrada |
| FechaSalida | DATE | Fecha de salida |
| NumeroPersonas | INT | Personas declaradas |
| ServicioLavanderia | BIT | Incluye lavandería ($18.000) |
| ValorTotal | DECIMAL | Total calculado |
| Estado | INT | 1=Pendiente, 2=Confirmada, 3=Cancelada |

**DetallesReserva**

| Campo | Tipo | Descripción |
|---|---|---|
| Id | INT PK | Identificador |
| ReservaId | INT FK | Reserva padre |
| AlojamientoId | INT FK | Alojamiento incluido |
| ValorNoche | DECIMAL | Tarifa aplicada en el momento |

---

## 5. Lógica de disponibilidad y reservas

### Consulta de disponibilidad

1. El usuario selecciona una sede e ingresa fechas y número de personas.
2. `DisponibilidadController` delega a `DisponibilidadService`.
3. El servicio llama a `IAlojamientoRepository.GetDisponiblesPorPersonasAsync`, que ejecuta `sp_HabitacionesDisponiblesPersonas` vía `FromSqlInterpolated`.
4. Por cada alojamiento disponible, se consulta la tarifa ordinaria (`GetTarifaOrdinarioAsync`) y la tarifa especial lunes-jueves (`GetTarifaEspecialAsync`).
5. Se devuelve un `DisponibilidadResultDto` con la lista de alojamientos, sus tarifas y el estado de disponibilidad.

### Detección de conflictos de fechas

El SP usa la lógica estándar de solapamiento de intervalos:

```sql
WHERE r.Estado <> 3  -- excluye canceladas
  AND r.FechaLlegada < @FechaFin
  AND r.FechaSalida  > @FechaInicio
```

Un alojamiento está ocupado si existe una reserva activa cuyo rango se solapa con el rango solicitado.

### Creación de una reserva

1. El usuario selecciona alojamientos disponibles, activa lavandería (opcional) y añade observaciones.
2. El botón **Calcular** invoca `TarifaService.CalcularTarifaAsync`, que llama a `sp_CalcularTarifaReserva` con un XML de IDs de alojamientos.
3. El SP calcula subtotales por alojamiento (considerando temporada activa y personas adicionales) y devuelve el valor total.
4. El botón **Confirmar** envía el formulario completo a `ReservaController.Confirmar`, que crea la `Reserva` y sus `DetallesReserva` en una sola transacción via `UnitOfWork.CommitAsync()`.

### Cancelación

- **Usuario propio:** `ReservaService.CancelarReservaAsync` verifica que la reserva pertenezca al usuario antes de cambiar `Estado = Cancelada`.
- **Administrador:** `ReservaService.CancelarReservaAdminAsync` omite la verificación de propietario.

---

## 6. Procedimientos almacenados

### sp_HabitacionesDisponiblesFechas

**Parámetros:** `@SedeId INT`, `@FechaInicio DATE`, `@FechaFin DATE`

Retorna todos los alojamientos activos de la sede que no tienen reserva confirmada o pendiente en el rango de fechas indicado. El resultado incluye todas las columnas de la entidad `Alojamiento` para compatibilidad con el mapeo de EF Core.

### sp_HabitacionesDisponiblesPersonas

**Parámetros:** `@SedeId INT`, `@FechaInicio DATE`, `@FechaFin DATE`, `@NumeroPersonas INT`

Igual que el anterior, con el filtro adicional `CapacidadMaxima >= @NumeroPersonas`. Permite mostrar solo alojamientos que pueden alojar al grupo.

### sp_ConsultarTarifas

**Parámetros:** `@SedeId INT`, `@Fecha DATE`, `@NumeroPersonas INT`, `@TipoAlojamiento INT = NULL`

Retorna las tarifas vigentes para una sede en una fecha dada, cruzando `Tarifas` con `Temporadas` (cuyo rango incluye la fecha) y filtrando por rango de personas. Calcula también el costo por personas adicionales cuando el grupo supera `PersonasMaximas`.

### sp_CalcularTarifaReserva

**Parámetros:** `@SedeId INT`, `@AlojamientosXml XML`, `@FechaInicio DATE`, `@FechaFin DATE`, `@NumeroPersonas INT`, `@Lavanderia BIT = 0`

Recibe un XML con los IDs de alojamientos seleccionados (`<ids><id>1</id><id>2</id></ids>`). Calcula el número de noches, aplica la tarifa vigente para cada alojamiento, suma costos por personas adicionales y el servicio de lavandería ($18.000). Devuelve un resumen con el valor total y el detalle por alojamiento.

---

## 7. Tecnologías y componentes

| Componente | Versión | Uso |
|---|---|---|
| .NET / C# | 10 | Plataforma base |
| ASP.NET Core MVC | 10 | Framework web, controladores y vistas Razor |
| Entity Framework Core | 10 | ORM, migraciones, mapeo objeto-relacional |
| SQL Server (azure-sql-edge) | 2019 (ARM64) | Motor de base de datos |
| ASP.NET Core Identity | 10 | Autenticación, autorización por roles, hash de contraseñas |
| MailKit | 4.x | Envío de correos SMTP (recuperación de contraseña) |
| Bootstrap | 5.3 | Estilos y componentes de interfaz |
| jQuery | 3.7 | Validación del lado del cliente |

---

## 8. Instrucciones para ejecutar el proyecto

### Requisitos previos

- .NET 10 SDK
- Docker Desktop
- `sqlcmd` (incluido con SQL Server tools o instalable via Homebrew en Mac)

### Paso 1 — Iniciar SQL Server en Docker

```bash
docker run -e "ACCEPT_EULA=1" \
           -e "MSSQL_SA_PASSWORD=ReservasApp@2024" \
           -p 1433:1433 \
           --name sqlserver \
           -d mcr.microsoft.com/azure-sql-edge
```

Esperar ~15 segundos a que el servidor esté listo.

### Paso 2 — Ejecutar la aplicación (crea las tablas)

```bash
cd src/SistemaReservas.Web
dotnet run
```

Al iniciar en modo `Development`, la aplicación ejecuta automáticamente las migraciones de EF Core (crea la base de datos y todas las tablas) y crea el usuario administrador por defecto.

### Paso 3 — Cargar procedimientos almacenados y datos iniciales

En otra terminal, con la aplicación ya iniciada:

```bash
GODEBUG=x509negativeserial=1 sqlcmd \
  -S localhost,1433 -U sa -P "ReservasApp@2024" \
  --trust-server-certificate \
  -i database/SistemaReservas_Entrega.sql
```

### Paso 4 — Configurar SMTP (opcional, para recuperación de contraseña)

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

`Clave` debe ser una App Password de Gmail (Google Account → Seguridad → Verificación en dos pasos → Contraseñas de aplicaciones).

### Paso 5 — Acceder al sistema

Abrir en el navegador: `http://localhost:5062`

**Credenciales de administrador:**

| Campo | Valor |
|---|---|
| Usuario | `admin` |
| Contraseña | `1234` |

---

## 9. Entregables

| Archivo | Descripción |
|---|---|
| `database/SistemaReservas_Entrega.sql` | Script completo: SPs + datos iniciales (requiere que EF Core haya creado las tablas) |
| `SistemaReservas.zip` | Proyecto de Visual Studio comprimido |
| `DocumentoTecnico.pdf` | Este documento |
