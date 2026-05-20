# Sistema de Reservas - Sedes Recreativas y Apartamentos

Prueba técnica para el cargo de Analista Desarrollador .NET.

---

## Stack tecnológico

| Capa | Tecnología |
|------|-----------|
| Base de datos | SQL Server (Docker: `azure-sql-edge`, compatible con Mac M-series) |
| ORM | Entity Framework Core 10 (Code First, migraciones automáticas) |
| Autenticación | ASP.NET Core Identity |
| Backend | C# / ASP.NET Core 10 MVC |
| Arquitectura | N-Tier: Domain → Data → Services → Web |
| Frontend | Bootstrap 5 |
| Email | MailKit (SMTP, Gmail App Password) |

---

## Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- `sqlcmd` (opcional, para cargar el script SQL de entrega)

---

## Puesta en marcha

### 1. Levantar SQL Server

```bash
docker run -e "ACCEPT_EULA=1" \
           -e "MSSQL_SA_PASSWORD=ReservasApp@2024" \
           -p 1433:1433 \
           --name sqlserver \
           -d mcr.microsoft.com/azure-sql-edge
```

Esperar ~15 segundos a que el contenedor arranque por completo antes de continuar.

### 2. Ejecutar la aplicación (crea las tablas automáticamente)

```bash
cd src/SistemaReservas.Web
dotnet run
```

Al iniciar en modo `Development`, la aplicación:

1. Aplica las migraciones de EF Core (`MigrateAsync`) — crea todas las tablas de Identity y del negocio.
2. Crea el usuario administrador por defecto (`admin` / `1234`) si no existe.

La consola mostrará la URL, por ejemplo: `https://localhost:5001` o `http://localhost:5062`.

> **Importante:** ejecutar `dotnet run` **antes** de cargar el script SQL, ya que las tablas las crea EF Core.

### 3. Cargar procedimientos almacenados y datos iniciales

Con la aplicación ya iniciada al menos una vez (tablas creadas), cargar el script de entrega:

```bash
GODEBUG=x509negativeserial=1 sqlcmd \
  -S localhost,1433 -U sa -P "ReservasApp@2024" \
  --trust-server-certificate \
  -i database/SistemaReservas_Entrega.sql
```

El script `SistemaReservas_Entrega.sql` contiene:
- Selección de la base de datos `SistemaReservas`
- Creación (o actualización) de los 4 procedimientos almacenados
- Datos iniciales de sedes, alojamientos y tarifas (idempotente, no duplica si ya existen)

> El script **no** crea tablas; eso lo maneja exclusivamente EF Core.

---

## Configurar SMTP (recuperación de contraseña)

Editar `src/SistemaReservas.Web/appsettings.json` y reemplazar los valores en la sección `Email`:

```json
"Email": {
  "Host": "smtp.gmail.com",
  "Puerto": "587",
  "De": "noreply@sistemareservas.com",
  "Usuario": "TU_CORREO@gmail.com",
  "Clave": "TU_APP_PASSWORD"
}
```

| Campo | Descripción |
|-------|-------------|
| `Usuario` | Tu dirección de Gmail completa, ej. `juan@gmail.com` |
| `Clave` | **App Password** de Gmail (16 caracteres, no la contraseña de la cuenta) |

**Cómo generar un App Password:**  
Google Account → Seguridad → Verificación en dos pasos → Contraseñas de aplicaciones → Crear.

Sin esta configuración, el login y el registro siguen funcionando normalmente; solo falla el flujo de "Olvidé mi contraseña".

---

## Credenciales por defecto

| Rol | Usuario | Contraseña |
|-----|---------|------------|
| Administrador | `admin` | `1234` |

Los usuarios normales se registran desde `/Account/Register`.

---

## Flujo de la aplicación

### Página de inicio (pública)

Al abrir la URL sin sesión iniciada, se muestra una **landing page** con:
- Descripción de las sedes recreativas y apartamentos disponibles.
- Botones **Iniciar sesión** y **Registrarse**.

### Registro e inicio de sesión

1. Ir a **Registrarse** e ingresar: nombre completo, número de documento, fecha de nacimiento, nombre de usuario, correo electrónico y contraseña.
2. Iniciar sesión con usuario y contraseña.
3. Tras autenticarse, se redirige automáticamente al **catálogo de sedes**.

### Flujo de reserva (usuario autenticado)

```
Catálogo de Sedes
      ↓  (seleccionar sede)
Consulta de Disponibilidad
  · Ingresar fecha de llegada, fecha de salida y número de personas
  · Ver tabla con alojamientos disponibles, capacidad, tarifa ordinaria y tarifa especial (lunes-jueves)
      ↓  (botón "Reservar")
Formulario de Reserva
  · Seleccionar uno o más alojamientos con checkbox
  · Activar servicio de lavandería (opcional)
  · Agregar observaciones (opcional)
  · Botón "Calcular" → muestra valor total estimado sin confirmar
  · Botón "Confirmar Reserva" → crea la reserva y redirige a Mis Reservas
      ↓
Mis Reservas
  · Ver todas las reservas propias con estado (Pendiente / Confirmada / Cancelada)
  · Ver detalle completo de cada reserva
  · Cancelar reservas propias con estado Pendiente o Confirmada
```

### Perfil de usuario

Desde el menú superior → nombre del usuario → **Mi Perfil**:
- Ver y editar datos personales (nombre, documento, fecha de nacimiento, correo).
- Cambiar contraseña.

### Recuperación de contraseña

En la pantalla de login → **¿Olvidaste tu contraseña?**:
1. Ingresar el correo registrado.
2. Recibir un correo con enlace de restablecimiento (requiere SMTP configurado).
3. Crear nueva contraseña.

---

## Flujo del administrador

El administrador tiene acceso a todo lo anterior y adicionalmente:

### Gestión de sedes

Menú superior → **Sedes** → botón **Nueva Sede**:
- Crear sede (nombre, dirección, descripción, tipo).
- Editar datos de una sede existente.
- Eliminar sede (solo si no tiene reservas activas).

### Gestión de alojamientos

Desde el detalle de una sede → **Alojamientos**:
- Crear alojamientos dentro de la sede (número, descripción, tipo, capacidad, amenidades).
- Editar y eliminar alojamientos.

### Todas las reservas

Menú superior → **Todas las Reservas** (visible solo para Admin):
- Ver reservas de todos los usuarios con nombre del titular.
- Ver detalle de cualquier reserva.
- Cancelar cualquier reserva sin restricción de usuario.

---

## Sedes y alojamientos disponibles

| Sede | Tipo | Alojamientos |
|------|------|-------------|
| Villeta | Sede recreativa | Habitaciones tipo 1 y 2 |
| El Placer | Sede recreativa | Habitaciones tipo 2 (dos habitaciones) |
| Gonzalo Morante | Sede recreativa | Habitaciones tipo 1 |
| Tablones | Sede recreativa | Habitaciones tipo 1 |
| Manguruma | Sede recreativa | Habitaciones tipo 2 |
| Federman | Sede recreativa | Habitaciones tipo 1 |
| Reina 1 (Santa Marta) | Apartamento | Apartamento completo |
| Suramericana (Medellín) | Apartamento | Apartamento completo |

**Tarifas especiales lunes a jueves:** disponibles en sedes recreativas con descuento respecto a la tarifa ordinaria.

---

## Procedimientos almacenados

| SP | Descripción |
|----|-------------|
| `sp_HabitacionesDisponiblesFechas` | Alojamientos sin conflicto de fechas en una sede |
| `sp_HabitacionesDisponiblesPersonas` | Igual al anterior con filtro adicional por capacidad mínima |
| `sp_ConsultarTarifas` | Tarifas vigentes por sede, fecha y número de personas |
| `sp_CalcularTarifaReserva` | Valor total de una reserva (recibe XML con IDs de alojamientos) |

---

## Estructura del proyecto

```
SistemaReservas.slnx
├── src/
│   ├── SistemaReservas.Domain/
│   │   ├── Entities/          # Entidades: Sede, Alojamiento, Reserva, Tarifa, Temporada
│   │   ├── Enums/             # TipoAlojamiento, TipoTemporada, EstadoReserva
│   │   └── Interfaces/        # Contratos de repositorios e IUnitOfWork
│   ├── SistemaReservas.Data/
│   │   ├── Context/           # AppDbContext (EF Core)
│   │   ├── Identity/          # ApplicationUser, IdentityDbContext
│   │   ├── Migrations/        # Migración InitialCreate
│   │   └── Repositories/      # Implementaciones de repositorios + UnitOfWork
│   ├── SistemaReservas.Services/
│   │   ├── DTOs/              # ReservaDto, DisponibilidadDto, etc.
│   │   ├── Interfaces/        # IReservaService, ITarifaService, IDisponibilidadService
│   │   └── Implementations/   # ReservaService, TarifaService, DisponibilidadService
│   └── SistemaReservas.Web/
│       ├── Controllers/       # AccountController, SedeController, ReservaController, etc.
│       ├── Views/             # Vistas Razor por controlador
│       ├── ViewModels/        # ViewModels tipados para cada formulario
│       ├── appsettings.json   # Cadena de conexión + config SMTP
│       └── Program.cs         # Configuración DI, Identity, migraciones automáticas
└── database/
    ├── scripts/
    │   ├── 01_CreateTables.sql        # Referencia (tablas creadas por EF Core)
    │   ├── 02_StoredProcedures.sql    # Fuente de los 4 SPs
    │   └── 03_SeedData.sql            # Datos iniciales (sedes, alojamientos, tarifas)
    └── SistemaReservas_Entrega.sql    # Script consolidado para entrega (SPs + datos)
```

---

## Solución de problemas frecuentes

### Puerto en uso al ejecutar `dotnet run`

```bash
kill $(lsof -ti :5062)
# o para cualquier proceso dotnet:
pkill -f "dotnet run"
```

### Reducir logs de EF Core en consola

Cambiar en `appsettings.Development.json`:

```json
"Logging": {
  "LogLevel": {
    "Microsoft.EntityFrameworkCore": "Warning"
  }
}
```

### El script SQL falla con "database does not exist"

Asegurarse de haber ejecutado `dotnet run` al menos una vez antes de correr `SistemaReservas_Entrega.sql`, ya que EF Core es quien crea la base de datos.

### El contenedor Docker no acepta conexiones

Esperar al menos 15 segundos tras iniciar el contenedor. Verificar estado:

```bash
docker logs sqlserver
```

Buscar el mensaje `SQL Server is now ready for client connections` antes de continuar.
