# Sistema de Reservas - Documento Tecnico
## Prueba Tecnica - Desarrollador .NET

---

## 1. Descripcion General

El Sistema de Reservas es una aplicacion web desarrollada para la gestion de reservas en sedes recreativas y apartamentos. Permite a los usuarios consultar disponibilidad, realizar reservas, gestionar su perfil y recuperar su contrasena mediante SMTP.

---

## 2. Arquitectura

El proyecto sigue una arquitectura en capas N-Tier con alta cohesion y bajo acoplamiento, separando responsabilidades mediante interfaces y la inyeccion de dependencias de ASP.NET Core.

### 2.1 Capas del Sistema

```
SistemaReservas.slnx
├── SistemaReservas.Domain      (Nucleo - sin dependencias externas)
├── SistemaReservas.Data        (Acceso a datos - EF Core + Identity)
├── SistemaReservas.Services    (Logica de negocio - MailKit, Config)
└── SistemaReservas.Web         (Presentacion - ASP.NET Core MVC)
```

#### SistemaReservas.Domain
- Entidades del dominio puras (sin referencias a ORM ni frameworks externos)
- Enumeraciones: TipoSede, TipoAlojamiento, TipoTemporada, EstadoReserva
- Interfaces de repositorios e IUnitOfWork
- Sin dependencias NuGet adicionales

#### SistemaReservas.Data
- Implementacion de repositorios con Entity Framework Core 10
- Contexto de base de datos (AppDbContext extiende IdentityDbContext)
- ApplicationUser (extiende IdentityUser con campos adicionales del negocio)
- Configuraciones Fluent API para mapeo preciso de tablas
- Patron Unit of Work

#### SistemaReservas.Services
- Servicios de aplicacion que encapsulan la logica de negocio
- DTOs para comunicacion entre capas
- Servicio de email con MailKit (SMTP)
- Sin referencias directas a Data ni a Web

#### SistemaReservas.Web
- Controladores MVC con inyeccion de interfaces de servicio
- ViewModels especificos para cada formulario
- Vistas Razor con Bootstrap 5
- Configuracion de DI, autenticacion y autorizacion en Program.cs

### 2.2 Patrones Aplicados

| Patron | Implementacion |
|--------|----------------|
| Repository | IRepository<T> + implementaciones concretas por entidad |
| Unit of Work | IUnitOfWork agrupa todos los repositorios y CommitAsync() |
| Dependency Injection | Interfaces registradas en Program.cs, usadas en controladores |
| DTO | Objetos de transferencia entre Services y Web |
| Fluent API | Configuraciones EF Core en archivos IEntityTypeConfiguration<T> |

---

## 3. Modelo de Base de Datos

### 3.1 Diagrama de Entidades

```
AspNetUsers (Identity)
    |
    +---< Reservas
              |
              +---< DetallesReserva >--- Alojamientos >--- Sedes
                                              |                |
                                         Habitaciones     Alojamientos
                                              |
                                    Tarifas >--- Temporadas
```

### 3.2 Tablas Principales

#### Sedes
| Columna | Tipo | Descripcion |
|---------|------|-------------|
| Id | INT IDENTITY PK | Identificador |
| Nombre | NVARCHAR(200) | Nombre de la sede |
| Descripcion | NVARCHAR(1000) | Descripcion detallada |
| Ubicacion | NVARCHAR(200) | Ciudad o municipio |
| Tipo | INT | 1=SedeRecreativa, 2=Apartamento |
| CapacidadMaxima | INT | Capacidad total de personas |
| ImagenUrl | NVARCHAR(500) NULL | URL de imagen |
| Activa | BIT | Disponible para reservas |

#### Alojamientos
| Columna | Tipo | Descripcion |
|---------|------|-------------|
| Id | INT IDENTITY PK | Identificador |
| SedeId | INT FK | Referencia a Sedes |
| Numero | NVARCHAR(10) | Numero de habitacion/apartamento |
| Tipo | INT | 1=UnaHabitacion, 2=DosHabitaciones, 3=Apartamento |
| CapacidadMaxima | INT | Personas maximas |
| TieneCocineta | BIT | Amenidad |
| TieneBano | BIT | Amenidad |
| TieneTelevision | BIT | Amenidad |
| TieneNevera | BIT | Amenidad |
| TieneTerrazaComedor | BIT | Amenidad |
| Activo | BIT | Disponible |

#### Reservas
| Columna | Tipo | Descripcion |
|---------|------|-------------|
| Id | INT IDENTITY PK | Identificador |
| UserId | NVARCHAR(450) FK | FK a AspNetUsers.Id |
| SedeId | INT FK | Referencia a Sedes |
| FechaReserva | DATETIME2 | Fecha y hora de creacion |
| FechaLlegada | DATE | Fecha de llegada |
| FechaSalida | DATE | Fecha de salida |
| NumeroPersonas | INT | Cantidad de personas |
| ServicioLavanderia | BIT | Incluye lavanderia |
| ValorTotal | DECIMAL(18,2) | Total calculado |
| Estado | INT | 1=Pendiente, 2=Confirmada, 3=Cancelada, 4=Completada |
| Observaciones | NVARCHAR(500) NULL | Notas adicionales |

#### Tarifas
| Columna | Tipo | Descripcion |
|---------|------|-------------|
| Id | INT IDENTITY PK | Identificador |
| AlojamientoId | INT FK | Referencia a Alojamientos |
| TemporadaId | INT FK | Referencia a Temporadas |
| PersonasMinimas | INT | Rango de personas (minimo) |
| PersonasMaximas | INT | Rango de personas (maximo) |
| ValorNoche | DECIMAL(18,2) | Valor por noche |
| ValorPersonaAdicional | DECIMAL(18,2) | Cargo por persona adicional |

---

## 4. Procedimientos Almacenados

### 4.1 sp_HabitacionesDisponiblesFechas

Retorna los alojamientos disponibles en una sede para un rango de fechas.

**Parametros:**
- @SedeId INT
- @FechaInicio DATE
- @FechaFin DATE

**Logica de disponibilidad (formula de solapamiento de intervalos):**
```sql
-- Un alojamiento NO esta disponible si existe una reserva que se solapa:
r.FechaLlegada < @FechaFin AND r.FechaSalida > @FechaInicio
-- Se excluyen reservas en estado Cancelada (Estado = 3)
```

### 4.2 sp_HabitacionesDisponiblesPersonas

Extiende sp_HabitacionesDisponiblesFechas agregando un filtro de capacidad.

**Parametros adicionales:**
- @NumeroPersonas INT

**Filtro adicional:**
```sql
AND a.CapacidadMaxima >= @NumeroPersonas
```

### 4.3 sp_ConsultarTarifas

Retorna las tarifas vigentes para los alojamientos de una sede, con calculo inline del costo por personas adicionales.

**Parametros:**
- @SedeId INT
- @FechaInicio DATE (para identificar la temporada activa)
- @NumeroPersonas INT

**Resultado:** AlojamientoId, Numero, Tipo, CapacidadMaxima, Temporada, ValorNoche, PersonasAdicionales, CostoPersonasAdicionales

### 4.4 sp_CalcularTarifaReserva

Calcula el costo total de una reserva con multiples alojamientos pasados como XML.

**Parametros:**
- @AlojamientosXml XML (lista de AlojamientoId)
- @FechaInicio DATE
- @FechaFin DATE
- @NumeroPersonas INT
- @ServicioLavanderia BIT

**Logica:**
```sql
DECLARE @NumeroNoches INT = DATEDIFF(DAY, @FechaInicio, @FechaFin)
-- Tabla temporal #DetalleCalculo por cada alojamiento
-- ValorLavanderia = 18000 (constante del negocio)
-- Retorna dos result sets: resumen y detalle por alojamiento
```

---

## 5. Stack Tecnologico

| Componente | Tecnologia | Version |
|------------|-----------|---------|
| Framework | ASP.NET Core MVC | 10.0 |
| Lenguaje | C# | 13 |
| ORM | Entity Framework Core | 10.0.8 |
| Base de datos | Microsoft SQL Server | Azure SQL Edge (Docker) |
| Identidad | ASP.NET Core Identity | 10.0 |
| Email SMTP | MailKit | 4.x |
| Frontend | Bootstrap 5 | 5.3 |
| Contenedor DB | Docker (azure-sql-edge) | ARM64 |

---

## 6. Seguridad

- Autenticacion: ASP.NET Core Identity con PIN de 4 digitos (configuracion personalizada de PasswordOptions)
- Autorizacion: [Authorize] en controladores y acciones protegidas; rol Admin para CRUD de sedes
- CSRF: AntiForgeryToken en todos los formularios POST
- Contrasenas: Hasheadas con BCrypt mediante PasswordHasher de Identity
- Recuperacion: Token de un solo uso generado por UserManager.GeneratePasswordResetTokenAsync
- Bloqueo de cuenta: lockoutOnFailure: true en SignInManager.PasswordSignInAsync

---

## 7. Instrucciones de Ejecucion

### 7.1 Prerequisitos

- .NET SDK 10.0 (https://dot.net/download)
- Docker Desktop
- macOS / Linux / Windows

### 7.2 Levantar la Base de Datos

```bash
# Iniciar SQL Server en Docker (ARM64 / Mac M-series)
cd database
docker compose up -d

# Verificar que el contenedor esta corriendo
docker ps

# En Mac M-series, si hay error de certificado TLS, usar:
export GODEBUG=x509negativeserial=1

# Ejecutar scripts de base de datos
sqlcmd -S localhost,1433 -U sa -P "ReservasApp@2024" \
  --trust-server-certificate \
  -i scripts/01_CreateTables.sql

sqlcmd -S localhost,1433 -U sa -P "ReservasApp@2024" \
  --trust-server-certificate \
  -i scripts/02_StoredProcedures.sql

sqlcmd -S localhost,1433 -U sa -P "ReservasApp@2024" \
  --trust-server-certificate \
  -i scripts/03_SeedData.sql
```

### 7.3 Migraciones EF Core

```bash
# Instalar herramienta global (si no esta instalada)
dotnet tool install --global dotnet-ef

# Aplicar migracion desde la raiz del proyecto
dotnet ef database update \
  --project src/SistemaReservas.Data \
  --startup-project src/SistemaReservas.Web
```

### 7.4 Ejecutar la Aplicacion

```bash
cd src/SistemaReservas.Web
dotnet run --urls "http://localhost:5000"
```

Abrir el navegador en: http://localhost:5000

### 7.5 Configuracion SMTP (opcional)

En `src/SistemaReservas.Web/appsettings.json`:

```json
"Email": {
  "Host": "smtp.gmail.com",
  "Puerto": "587",
  "De": "correo@gmail.com",
  "Usuario": "correo@gmail.com",
  "Clave": "app-password-generada"
}
```

Para Gmail, generar una contrasena de aplicacion en: https://myaccount.google.com/apppasswords

---

## 8. Flujo Principal de Uso

1. **Registro**: El usuario se registra con numero de documento (4 digitos de PIN como clave)
2. **Login**: Autenticacion con numero de documento y PIN
3. **Catalogo de Sedes**: Vista publica con listado de sedes y apartamentos disponibles
4. **Consulta de Disponibilidad**: Seleccionar sede, ingresar fechas y numero de personas
5. **Crear Reserva**: Seleccionar alojamientos disponibles, opcionalmente servicio de lavanderia
6. **Calcular**: Ver el desglose de costos antes de confirmar
7. **Confirmar**: La reserva queda en estado Pendiente
8. **Mis Reservas**: El usuario puede ver el historial y cancelar reservas activas
9. **Actualizar Datos**: El usuario puede modificar su perfil

---

## 9. Estructura de Archivos

```
prueba-tecnica-EstrategiaSegura/
├── SistemaReservas.slnx
├── database/
│   ├── docker-compose.yml
│   └── scripts/
│       ├── 01_CreateTables.sql
│       ├── 02_StoredProcedures.sql
│       └── 03_SeedData.sql
├── docs/
│   └── DocumentoTecnico.md (este archivo)
└── src/
    ├── SistemaReservas.Domain/
    │   ├── Entities/        (Sede, Alojamiento, Habitacion, Reserva, ...)
    │   ├── Enums/           (TipoSede, TipoAlojamiento, EstadoReserva, ...)
    │   └── Interfaces/      (IRepository, IUnitOfWork, ...)
    ├── SistemaReservas.Data/
    │   ├── Context/         (AppDbContext)
    │   ├── Configurations/  (Fluent API mappings)
    │   ├── Identity/        (ApplicationUser)
    │   ├── Migrations/
    │   ├── Repositories/    (implementaciones concretas)
    │   └── UnitOfWork.cs
    ├── SistemaReservas.Services/
    │   ├── DTOs/            (objetos de transferencia)
    │   ├── Interfaces/      (ISedeService, IReservaService, ...)
    │   └── Implementations/ (logica de negocio)
    └── SistemaReservas.Web/
        ├── Controllers/     (Account, Sede, Disponibilidad, Reserva)
        ├── Views/           (Razor views por controlador)
        ├── ViewModels/
        ├── Program.cs
        └── appsettings.json
```

---

## 10. Datos de Prueba Incluidos

| Sede | Tipo | Ubicacion | Alojamientos |
|------|------|-----------|--------------|
| Sede Recreativa Villeta | Recreativa | Villeta, Cundinamarca | 8 habitaciones (cap. 4 c/u) |
| Sede Recreativa El Placer | Recreativa | Fusagasuga | - |
| Sede Gonzalo Morante | Recreativa | Chinchina, Caldas | - |
| Sede Tablones | Recreativa | Palmira, Valle | - |
| Sede Manguruma | Recreativa | Santa Fe de Antioquia | - |
| Sede Federman | Recreativa | Bogota | - |
| Edificio Suramericana | Apartamento | Medellin | - |
| Edificio Reina 1 | Apartamento | Santa Marta | 3 apartamentos (202, 301, 401) |

**Temporadas configuradas:** Baja/Alta 2024, Baja/Alta 2025, Especial Lun-Jue 2024

**Tarifas Villeta:**
- Baja/Alta Temporada: $70.000/noche, persona adicional $16.000
- Especial Lun-Jue: $27.000/noche, persona adicional $11.000

**Tarifas Santa Marta (Apt. 202):**
- Baja Temporada: $103.000/noche
- Alta Temporada: $143.000/noche
