-- ============================================================
-- SistemaReservas_Entrega.sql
-- Script de entrega - Sistema de Reservas
--
-- IMPORTANTE: Este script asume que la aplicacion ya ejecuto
-- "dotnet run" al menos una vez (lo cual crea todas las tablas
-- via EF Core migrations automaticamente).
--
-- Este script crea/recrea:
--   1. La base de datos (si no existe)
--   2. Los 4 procedimientos almacenados
--   3. Los datos iniciales (sedes, alojamientos, tarifas)
--
-- Ejecutar con: sqlcmd -S localhost,1433 -U sa -P "..." --trust-server-certificate -i SistemaReservas_Entrega.sql
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'SistemaReservas')
    CREATE DATABASE SistemaReservas;
GO

USE SistemaReservas;
GO

-- ============================================================
-- PROCEDIMIENTOS ALMACENADOS
-- ============================================================

-- SP 1: Alojamientos disponibles por rango de fechas
CREATE OR ALTER PROCEDURE sp_HabitacionesDisponiblesFechas
    @SedeId         INT,
    @FechaInicio    DATE,
    @FechaFin       DATE
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        a.Id, a.SedeId, a.Numero, a.Descripcion, a.Tipo,
        a.CapacidadMaxima, a.TieneCocineta, a.TieneBano,
        a.TieneTelevision, a.TieneNevera, a.TieneTerrazaComedor, a.Activo
    FROM Alojamientos a
    WHERE a.SedeId = @SedeId
      AND a.Activo = 1
      AND a.Id NOT IN (
          SELECT DISTINCT d.AlojamientoId
          FROM DetallesReserva d
          INNER JOIN Reservas r ON r.Id = d.ReservaId
          WHERE r.Estado <> 3
            AND r.FechaLlegada < @FechaFin
            AND r.FechaSalida  > @FechaInicio
      )
    ORDER BY a.Numero;
END
GO

-- SP 2: Alojamientos disponibles por fechas y capacidad minima
CREATE OR ALTER PROCEDURE sp_HabitacionesDisponiblesPersonas
    @SedeId         INT,
    @FechaInicio    DATE,
    @FechaFin       DATE,
    @NumeroPersonas INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        a.Id, a.SedeId, a.Numero, a.Descripcion, a.Tipo,
        a.CapacidadMaxima, a.TieneCocineta, a.TieneBano,
        a.TieneTelevision, a.TieneNevera, a.TieneTerrazaComedor, a.Activo
    FROM Alojamientos a
    WHERE a.SedeId          = @SedeId
      AND a.Activo          = 1
      AND a.CapacidadMaxima >= @NumeroPersonas
      AND a.Id NOT IN (
          SELECT DISTINCT d.AlojamientoId
          FROM DetallesReserva d
          INNER JOIN Reservas r ON r.Id = d.ReservaId
          WHERE r.Estado <> 3
            AND r.FechaLlegada < @FechaFin
            AND r.FechaSalida  > @FechaInicio
      )
    ORDER BY a.Numero;
END
GO

-- SP 3: Tarifas vigentes para una sede, fecha y numero de personas
CREATE OR ALTER PROCEDURE sp_ConsultarTarifas
    @SedeId          INT,
    @Fecha           DATE,
    @NumeroPersonas  INT,
    @TipoAlojamiento INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        s.Nombre            AS NombreSede,
        a.Id                AS AlojamientoId,
        a.Numero            AS NumeroAlojamiento,
        a.Tipo              AS TipoAlojamiento,
        a.CapacidadMaxima,
        tp.Nombre           AS NombreTemporada,
        tp.Tipo             AS TipoTemporada,
        t.PersonasMinimas,
        t.PersonasMaximas,
        t.ValorNoche,
        t.ValorPersonaAdicional,
        CASE WHEN @NumeroPersonas > t.PersonasMaximas
             THEN (@NumeroPersonas - t.PersonasMaximas) * t.ValorPersonaAdicional
             ELSE 0
        END AS CostoPersonasAdicionales,
        t.ValorNoche +
        CASE WHEN @NumeroPersonas > t.PersonasMaximas
             THEN (@NumeroPersonas - t.PersonasMaximas) * t.ValorPersonaAdicional
             ELSE 0
        END AS ValorNocheTotal
    FROM Tarifas t
    INNER JOIN Alojamientos a ON a.Id  = t.AlojamientoId
    INNER JOIN Sedes s        ON s.Id  = a.SedeId
    INNER JOIN Temporadas tp  ON tp.Id = t.TemporadaId
    WHERE a.SedeId              = @SedeId
      AND a.Activo              = 1
      AND tp.FechaInicio       <= @Fecha
      AND tp.FechaFin          >= @Fecha
      AND t.PersonasMinimas    <= @NumeroPersonas
      AND t.PersonasMaximas    >= (CASE WHEN @NumeroPersonas < t.PersonasMaximas
                                        THEN @NumeroPersonas
                                        ELSE t.PersonasMaximas END)
      AND (@TipoAlojamiento IS NULL OR a.Tipo = @TipoAlojamiento)
    ORDER BY a.Numero, tp.Tipo;
END
GO

-- SP 4: Calculo del valor total de una reserva (recibe XML con IDs de alojamientos)
CREATE OR ALTER PROCEDURE sp_CalcularTarifaReserva
    @SedeId          INT,
    @AlojamientosXml XML,   -- formato: <ids><id>1</id><id>2</id></ids>
    @FechaInicio     DATE,
    @FechaFin        DATE,
    @NumeroPersonas  INT,
    @Lavanderia      BIT = 0
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @NumeroNoches    INT           = DATEDIFF(DAY, @FechaInicio, @FechaFin);
    DECLARE @CostoLavanderia DECIMAL(18,2) = CASE WHEN @Lavanderia = 1 THEN 18000 ELSE 0 END;

    DECLARE @AlojamientosIds TABLE (AlojamientoId INT);
    INSERT INTO @AlojamientosIds
    SELECT node.value('.', 'INT')
    FROM @AlojamientosXml.nodes('/ids/id') AS T(node);

    SELECT
        a.Id          AS AlojamientoId,
        a.Numero      AS NumeroAlojamiento,
        tp.Nombre     AS Temporada,
        t.ValorNoche,
        @NumeroNoches AS NumeroNoches,
        t.ValorNoche * @NumeroNoches AS SubtotalAlojamiento,
        CASE WHEN @NumeroPersonas > t.PersonasMaximas
             THEN (@NumeroPersonas - t.PersonasMaximas) * t.ValorPersonaAdicional * @NumeroNoches
             ELSE 0
        END AS SubtotalAdicionales
    INTO #DetalleCalculo
    FROM @AlojamientosIds ai
    INNER JOIN Alojamientos a ON a.Id  = ai.AlojamientoId
    INNER JOIN Tarifas t      ON t.AlojamientoId = a.Id
    INNER JOIN Temporadas tp  ON tp.Id = t.TemporadaId
    WHERE a.SedeId        = @SedeId
      AND tp.FechaInicio <= @FechaInicio
      AND tp.FechaFin    >= @FechaFin;

    -- Resumen totales
    SELECT
        COUNT(*)                 AS NumeroHabitaciones,
        @NumeroNoches            AS NumeroNoches,
        SUM(SubtotalAlojamiento) AS TotalAlojamientos,
        SUM(SubtotalAdicionales) AS TotalAdicionales,
        @CostoLavanderia         AS TotalLavanderia,
        SUM(SubtotalAlojamiento) + SUM(SubtotalAdicionales) + @CostoLavanderia AS ValorTotal
    FROM #DetalleCalculo;

    -- Detalle por alojamiento
    SELECT * FROM #DetalleCalculo;

    DROP TABLE #DetalleCalculo;
END
GO

PRINT 'Procedimientos almacenados creados/actualizados correctamente.';
GO

-- ============================================================
-- DATOS INICIALES (idempotentes - se pueden ejecutar varias veces)
-- ============================================================

IF NOT EXISTS (SELECT 1 FROM Sedes WHERE Nombre = 'Sede Recreativa Villeta')
BEGIN
    INSERT INTO Sedes (Nombre, Descripcion, Ubicacion, Tipo, CapacidadMaxima, Activa) VALUES
    ('Sede Recreativa Villeta',
     'Ubicada en el barrio San Jorge a poca distancia de la plaza central de Villeta, Cundinamarca.',
     'Villeta', 1, 32, 1),
    ('Sede Recreativa El Placer',
     'Ubicada en la vereda El Placer del municipio de Fusagasugá, a unos 10 minutos del casco urbano.',
     'Fusagasugá', 1, 34, 1),
    ('Sede Gonzalo Morante',
     'Sede recreativa ubicada en Chinchiná, Caldas.',
     'Chinchiná', 1, 30, 1),
    ('Sede Tablones',
     'Sede recreativa ubicada en Palmira, Valle del Cauca.',
     'Palmira', 1, 24, 1),
    ('Sede Manguruma',
     'Sede recreativa en Santa Fe de Antioquia.',
     'Santa Fe de Antioquia', 1, 46, 1),
    ('Sede Federman',
     'Sede recreativa en Bogotá con zona húmeda, gimnasio y servicios complementarios.',
     'Bogotá', 1, 16, 1),
    ('Edificio Suramericana',
     'Calle 49B N°64B-15, edificio Suramericana N°6. 5 habitaciones individuales. Cerca de la Universidad Nacional.',
     'Medellín', 2, 9, 1),
    ('Edificio Reina 1',
     'Carrera 3 N°7-85, centro urbano y turístico El Rodadero, a tres cuadras de la playa.',
     'Santa Marta', 2, 20, 1);
END
GO

DECLARE @VilletaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Recreativa Villeta' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @VilletaId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@VilletaId,'1','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'2','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'3','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'4','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'5','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'6','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'7','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'8','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1);
GO

DECLARE @ElPlacerId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Recreativa El Placer' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @ElPlacerId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@ElPlacerId,'1','Dos habitaciones con baño y televisor. Hab 1: cama doble y sencilla. Hab 2: cama sencilla.',          2,4,0,1,1,0,0,1),
    (@ElPlacerId,'2','Dos habitaciones con baño y televisor. Hab 1: cama doble y 4 sencillas. Hab 2: cama doble.',          2,6,0,1,1,0,0,1),
    (@ElPlacerId,'3','Una habitación con cama doble y 2 camas sencillas, baño y televisor.',                                2,4,0,1,1,0,0,1),
    (@ElPlacerId,'4','Dos habitaciones con baño y televisor. Hab 1: cama doble y sencilla. Hab 2: cama sencilla.',          2,4,0,1,1,0,0,1),
    (@ElPlacerId,'5','Sala con sofá-cama, hab con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',        2,4,1,1,1,1,1,1),
    (@ElPlacerId,'6','Sala con sofá-cama, hab con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',        2,4,1,1,1,1,1,1),
    (@ElPlacerId,'7','Sala con sofá-cama, hab con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',        2,4,1,1,1,1,1,1),
    (@ElPlacerId,'8','Sala con sofá-cama, hab con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',        2,4,1,1,1,1,1,1);
GO

DECLARE @MoranteId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Gonzalo Morante' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @MoranteId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@MoranteId,'1','Dos habitaciones, cocineta, baño y televisor. Hab 1: 2 camas sencillas + 2 adic. Hab 2: cama doble y sencilla.',2,6,1,1,1,0,0,1),
    (@MoranteId,'2','Dos habitaciones, cocineta, baño y televisor. Hab 1: cama doble y auxiliar. Hab 2: 2 camas sencillas.',        2,6,1,1,1,0,0,1),
    (@MoranteId,'3','Dos habitaciones, cocineta, 2 baños, sala comedor y televisor. Hab 1: cama doble. Hab 2: 2 sencillas.',        2,6,1,1,1,0,1,1),
    (@MoranteId,'4','Una habitación con cama doble y sencilla, cocineta, baño y televisor.',                                        1,3,1,1,1,0,0,1),
    (@MoranteId,'5','Una habitación con cama doble y sencilla, cocineta, baño, sala con sofá y televisor.',                         1,3,1,1,1,0,0,1),
    (@MoranteId,'6','Una habitación con cama doble y sencilla, cocineta, baño, sala con sofá y televisor.',                         1,3,1,1,1,0,0,1);
GO

DECLARE @TablonesId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Tablones' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @TablonesId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@TablonesId,'1','Una habitación con cama doble y camarote, cocineta con nevera, baño, televisor y comedor.',                       1,4,1,1,1,1,1,1),
    (@TablonesId,'2','Una habitación con cama doble y camarote, cocineta con nevera, baño, televisor y comedor.',                       1,4,1,1,1,1,1,1),
    (@TablonesId,'3','Dos habitaciones (hab 1: cama doble y camarote; hab 2: 2 camarotes), sala de estar, cocineta, baño y televisor.', 2,8,1,1,1,0,1,1),
    (@TablonesId,'4','Dos habitaciones (hab 1: cama doble y camarote; hab 2: 2 camarotes), sala de estar, cocineta, baño y televisor.', 2,8,1,1,1,0,1,1);
GO

DECLARE @MangurumaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Manguruma' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @MangurumaId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@MangurumaId,'1', 'Cama doble y camarote, baño y terraza, televisor.',                                          1,4,0,1,1,0,1,1),
    (@MangurumaId,'2', 'Cama doble, camarote y sofá-cama, baño y terraza, televisor.',                               1,5,0,1,1,0,1,1),
    (@MangurumaId,'3', 'Cama doble, camarote y sofá-cama, baño y terraza, televisor.',                               1,5,0,1,1,0,1,1),
    (@MangurumaId,'4', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'5', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'6', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'7', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'8', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'9', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'10','Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1),
    (@MangurumaId,'11','Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',            1,4,1,1,1,1,1,1);
GO

DECLARE @FedermanId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Federman' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @FedermanId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@FedermanId,'1','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1),
    (@FedermanId,'2','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1),
    (@FedermanId,'3','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1),
    (@FedermanId,'4','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1);
GO

DECLARE @SuramericanaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Suramericana' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @SuramericanaId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@SuramericanaId,'1','2 camas sencillas, baño privado.',1,2,0,1,0,0,0,1),
    (@SuramericanaId,'2','2 camas sencillas.',              1,2,0,0,0,0,0,1),
    (@SuramericanaId,'3','2 camas sencillas.',              1,2,0,0,0,0,0,1),
    (@SuramericanaId,'4','2 camas sencillas.',              1,2,0,0,0,0,0,1),
    (@SuramericanaId,'5','1 cama sencilla, baño privado.',  1,1,0,1,0,0,0,1);
GO

DECLARE @SantaMartaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Reina 1' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @SantaMartaId)
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@SantaMartaId,'202','Sala comedor, cocina, 2 baños, 3 habitaciones y parqueadero.',3,8,1,1,0,0,0,1),
    (@SantaMartaId,'301','Sala comedor, cocina, 1 baño, 2 habitaciones y parqueadero.' ,3,6,1,1,0,0,0,1),
    (@SantaMartaId,'401','Sala comedor, cocina, 1 baño, 2 habitaciones y parqueadero.' ,3,6,1,1,0,0,0,1);
GO

-- Temporadas 2024-2027 (idempotente por nombre)
INSERT INTO Temporadas (Nombre, Tipo, FechaInicio, FechaFin)
SELECT v.Nombre, v.Tipo, CAST(v.FI AS DATE), CAST(v.FF AS DATE)
FROM (VALUES
    ('Baja Temporada 2024',     1,'2024-01-01','2024-06-14'),
    ('Alta Temporada 2024',     2,'2024-06-15','2024-08-15'),
    ('Baja Temporada 2024 II',  1,'2024-08-16','2024-11-29'),
    ('Alta Temporada Dic 2024', 2,'2024-11-30','2024-12-31'),
    ('Especial Lun-Jue 2024',   3,'2024-01-01','2024-12-31'),
    ('Baja Temporada 2025',     1,'2025-01-15','2025-06-14'),
    ('Alta Temporada 2025',     2,'2025-06-15','2025-08-15'),
    ('Baja Temporada 2025 II',  1,'2025-08-16','2025-11-29'),
    ('Alta Temporada Dic 2025', 2,'2025-11-30','2025-12-31'),
    ('Especial Lun-Jue 2025',   3,'2025-01-01','2025-12-31'),
    ('Baja Temporada 2026',     1,'2026-01-15','2026-06-14'),
    ('Alta Temporada 2026',     2,'2026-06-15','2026-08-15'),
    ('Baja Temporada 2026 II',  1,'2026-08-16','2026-11-29'),
    ('Alta Temporada Dic 2026', 2,'2026-11-30','2026-12-31'),
    ('Especial Lun-Jue 2026',   3,'2026-01-01','2026-12-31'),
    ('Baja Temporada 2027',     1,'2027-01-15','2027-06-14'),
    ('Alta Temporada 2027',     2,'2027-06-15','2027-08-15'),
    ('Baja Temporada 2027 II',  1,'2027-08-16','2027-11-29'),
    ('Alta Temporada Dic 2027', 2,'2027-11-30','2027-12-31'),
    ('Especial Lun-Jue 2027',   3,'2027-01-01','2027-12-31')
) AS v(Nombre, Tipo, FI, FF)
WHERE NOT EXISTS (SELECT 1 FROM Temporadas WHERE Nombre = v.Nombre);
GO

-- Sedes recreativas tipo 1 (1 hab): $70k ordinario / $27k especial
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1, a.CapacidadMaxima,
    CASE t.Tipo WHEN 3 THEN 27000 ELSE 70000 END,
    CASE t.Tipo WHEN 3 THEN 11000 ELSE 16000 END
FROM Alojamientos a CROSS JOIN Temporadas t
WHERE a.SedeId IN (SELECT Id FROM Sedes WHERE Tipo = 1)
  AND a.Tipo = 1
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id);

-- Sedes recreativas tipo 2 (2 hab): $90k ordinario / $37k especial
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1, a.CapacidadMaxima,
    CASE t.Tipo WHEN 3 THEN 37000 ELSE 90000 END,
    CASE t.Tipo WHEN 3 THEN 11000 ELSE 16000 END
FROM Alojamientos a CROSS JOIN Temporadas t
WHERE a.SedeId IN (SELECT Id FROM Sedes WHERE Tipo = 1)
  AND a.Tipo = 2
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id);

-- Reina 1 Santa Marta: Baja/Alta temporada solamente
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1,
    CASE a.Numero WHEN '202' THEN 8 ELSE 6 END,
    CASE t.Tipo WHEN 2 THEN (CASE a.Numero WHEN '202' THEN 143000 ELSE 124000 END)
                ELSE        (CASE a.Numero WHEN '202' THEN 103000 ELSE  89000 END)
    END, 0
FROM Alojamientos a CROSS JOIN Temporadas t
WHERE a.SedeId = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Reina 1' ORDER BY Id)
  AND t.Tipo != 3
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id);

-- Suramericana: 1 persona $63k, 2 personas $75k, Baja/Alta temporada solamente
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1, 1, 63000, 0
FROM Alojamientos a CROSS JOIN Temporadas t
WHERE a.SedeId = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Suramericana' ORDER BY Id)
  AND t.Tipo != 3
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id AND PersonasMaximas = 1);

INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 2, 2, 75000, 0
FROM Alojamientos a CROSS JOIN Temporadas t
WHERE a.SedeId = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Suramericana' ORDER BY Id)
  AND a.CapacidadMaxima >= 2
  AND t.Tipo != 3
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id AND PersonasMaximas = 2);
GO

PRINT 'Script de entrega ejecutado correctamente.';
GO
