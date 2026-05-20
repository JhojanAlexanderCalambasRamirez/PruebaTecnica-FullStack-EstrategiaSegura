-- ============================================================
-- 01_CreateTables.sql
-- Crea todas las tablas del sistema si no existen (idempotente).
-- Ejecutar ANTES de 02_StoredProcedures.sql y 03_SeedData.sql.
-- NOTA: En produccion EF Core (dotnet run) crea estas tablas
--       automaticamente via migraciones. Este script es de referencia.
-- ============================================================

USE master;
GO

-- Crea la base de datos solo si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SistemaReservas')
    CREATE DATABASE SistemaReservas;
GO

USE SistemaReservas;
GO

-- ============================================================
-- TABLA: Sedes
-- Sedes recreativas (Tipo=1) y edificios de apartamentos (Tipo=2).
-- Activa=0 hace soft delete sin borrar datos historicos.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Sedes' AND xtype='U')
CREATE TABLE Sedes (
    Id              INT IDENTITY(1,1) PRIMARY KEY,
    Nombre          NVARCHAR(100)   NOT NULL,
    Descripcion     NVARCHAR(2000)  NOT NULL DEFAULT '',
    Ubicacion       NVARCHAR(200)   NOT NULL,
    Tipo            INT             NOT NULL,   -- 1=SedeRecreativa, 2=Apartamento
    CapacidadMaxima INT             NOT NULL DEFAULT 0,
    ImagenUrl       NVARCHAR(500)   NULL,
    Activa          BIT             NOT NULL DEFAULT 1
);
GO

-- ============================================================
-- TABLA: Alojamientos
-- Unidades reservables dentro de cada sede.
-- Tipo indica cuantas habitaciones tiene: 1=Una, 2=Dos, 3=Apartamento.
-- Las columnas TieneX registran las amenidades disponibles.
-- Activo=0 hace soft delete; los alojamientos inactivos no
-- aparecen en consultas de disponibilidad.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Alojamientos' AND xtype='U')
CREATE TABLE Alojamientos (
    Id                  INT IDENTITY(1,1) PRIMARY KEY,
    SedeId              INT             NOT NULL REFERENCES Sedes(Id),
    Numero              NVARCHAR(10)    NOT NULL,
    Descripcion         NVARCHAR(1000)  NOT NULL DEFAULT '',
    Tipo                INT             NOT NULL,   -- 1=UnaHabitacion, 2=DosHabitaciones, 3=Apartamento
    CapacidadMaxima     INT             NOT NULL,
    TieneCocineta       BIT             NOT NULL DEFAULT 0,
    TieneBano           BIT             NOT NULL DEFAULT 1,
    TieneTelevision     BIT             NOT NULL DEFAULT 1,
    TieneNevera         BIT             NOT NULL DEFAULT 0,
    TieneTerrazaComedor BIT             NOT NULL DEFAULT 0,
    Activo              BIT             NOT NULL DEFAULT 1
);
GO

-- ============================================================
-- TABLA: Habitaciones
-- Habitaciones individuales dentro de un alojamiento.
-- Detalle de camas disponibles por habitacion.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Habitaciones' AND xtype='U')
CREATE TABLE Habitaciones (
    Id                  INT IDENTITY(1,1) PRIMARY KEY,
    AlojamientoId       INT             NOT NULL REFERENCES Alojamientos(Id) ON DELETE CASCADE,
    Numero              NVARCHAR(10)    NOT NULL,
    TieneCamaDoble      BIT             NOT NULL DEFAULT 0,
    CantidadCamasSencillas INT          NOT NULL DEFAULT 0,
    CantidadCamarotes   INT             NOT NULL DEFAULT 0,
    TieneBanoPrivado    BIT             NOT NULL DEFAULT 0,
    TieneSofaCama       BIT             NOT NULL DEFAULT 0
);
GO

-- ============================================================
-- TABLA: Temporadas
-- Define los periodos de vigencia de las tarifas.
-- Tipo 1=BajaTemporada | 2=AltaTemporada | 3=EspecialLunesJueves
-- El constraint CHK garantiza que FechaFin no sea anterior a FechaInicio.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Temporadas' AND xtype='U')
CREATE TABLE Temporadas (
    Id           INT IDENTITY(1,1) PRIMARY KEY,
    Nombre       NVARCHAR(100)  NOT NULL,
    Tipo         INT            NOT NULL,   -- 1=BajaTemporada, 2=AltaTemporada, 3=EspecialLunesJueves
    FechaInicio  DATE           NOT NULL,
    FechaFin     DATE           NOT NULL,
    CONSTRAINT CHK_Temporada_Fechas CHECK (FechaFin >= FechaInicio)
);
GO

-- ============================================================
-- TABLA: Tarifas
-- Precio por noche segun alojamiento, temporada y rango de personas.
-- ValorPersonaAdicional se aplica cuando el grupo supera PersonasMaximas.
-- El constraint CHK garantiza coherencia en el rango de personas.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Tarifas' AND xtype='U')
CREATE TABLE Tarifas (
    Id                    INT IDENTITY(1,1) PRIMARY KEY,
    AlojamientoId         INT             NOT NULL REFERENCES Alojamientos(Id) ON DELETE CASCADE,
    TemporadaId           INT             NOT NULL REFERENCES Temporadas(Id),
    PersonasMinimas       INT             NOT NULL DEFAULT 1,
    PersonasMaximas       INT             NOT NULL DEFAULT 4,
    ValorNoche            DECIMAL(18,2)   NOT NULL,
    ValorPersonaAdicional DECIMAL(18,2)   NOT NULL DEFAULT 0,
    CONSTRAINT CHK_Tarifa_Personas CHECK (PersonasMaximas >= PersonasMinimas)
);
GO

-- ============================================================
-- TABLA: Reservas
-- Cabecera de cada reserva realizada por un usuario.
-- Estado: 1=Pendiente, 2=Confirmada, 3=Cancelada, 4=Completada.
-- UserId referencia la tabla AspNetUsers creada por Identity.
-- El constraint CHK garantiza que la salida sea posterior a la llegada.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Reservas' AND xtype='U')
CREATE TABLE Reservas (
    Id               INT IDENTITY(1,1) PRIMARY KEY,
    UserId           NVARCHAR(450)   NOT NULL,
    SedeId           INT             NOT NULL REFERENCES Sedes(Id),
    FechaReserva     DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
    FechaLlegada     DATE            NOT NULL,
    FechaSalida      DATE            NOT NULL,
    NumeroPersonas   INT             NOT NULL,
    ServicioLavanderia BIT           NOT NULL DEFAULT 0,
    ValorTotal       DECIMAL(18,2)   NOT NULL,
    Estado           INT             NOT NULL DEFAULT 1,   -- 1=Pendiente, 2=Confirmada, 3=Cancelada, 4=Completada
    Observaciones    NVARCHAR(500)   NULL,
    CONSTRAINT CHK_Reserva_Fechas CHECK (FechaSalida > FechaLlegada)
);
GO

-- ============================================================
-- TABLA: DetallesReserva
-- Una fila por cada alojamiento incluido en la reserva.
-- Guarda el ValorNoche en el momento de la reserva para
-- preservar el precio historico aunque la tarifa cambie despues.
-- ============================================================
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DetallesReserva' AND xtype='U')
CREATE TABLE DetallesReserva (
    Id             INT IDENTITY(1,1) PRIMARY KEY,
    ReservaId      INT             NOT NULL REFERENCES Reservas(Id) ON DELETE CASCADE,
    AlojamientoId  INT             NOT NULL REFERENCES Alojamientos(Id),
    ValorNoche     DECIMAL(18,2)   NOT NULL,
    NumeroNoches   INT             NOT NULL,
    Subtotal       DECIMAL(18,2)   NOT NULL
);
GO

PRINT 'Tablas creadas correctamente.';
GO
