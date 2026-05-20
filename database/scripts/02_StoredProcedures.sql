-- ============================================================
-- 02_StoredProcedures.sql
-- Crea o reemplaza los 4 procedimientos almacenados del sistema.
-- Usar CREATE OR ALTER para que sea idempotente (se puede
-- ejecutar multiples veces sin error).
-- ============================================================

USE SistemaReservas;
GO

-- ============================================================
-- SP 1: sp_HabitacionesDisponiblesFechas
-- Retorna todos los alojamientos activos de una sede que NO
-- tienen reserva activa solapada con el rango solicitado.
-- Logica de solapamiento de intervalos:
--   ocupado si: llegada_existente < @FechaFin
--           AND salida_existente  > @FechaInicio
-- Las reservas canceladas (Estado=3) se excluyen del bloqueo.
-- ============================================================
CREATE OR ALTER PROCEDURE sp_HabitacionesDisponiblesFechas
    @SedeId         INT,
    @FechaInicio    DATE,
    @FechaFin       DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id,
        a.SedeId,
        a.Numero,
        a.Descripcion,
        a.Tipo,
        a.CapacidadMaxima,
        a.TieneCocineta,
        a.TieneBano,
        a.TieneTelevision,
        a.TieneNevera,
        a.TieneTerrazaComedor,
        a.Activo
    FROM Alojamientos a
    WHERE a.SedeId = @SedeId
      AND a.Activo = 1
      AND a.Id NOT IN (
          -- Excluye alojamientos que ya tienen una reserva activa en esas fechas
          SELECT DISTINCT d.AlojamientoId
          FROM DetallesReserva d
          INNER JOIN Reservas r ON r.Id = d.ReservaId
          WHERE r.Estado <> 3                   -- Excluir canceladas
            AND r.FechaLlegada < @FechaFin
            AND r.FechaSalida  > @FechaInicio
      )
    ORDER BY a.Numero;
END
GO

-- ============================================================
-- SP 2: sp_HabitacionesDisponiblesPersonas
-- Igual que sp_HabitacionesDisponiblesFechas pero con un filtro
-- adicional: solo retorna alojamientos cuya CapacidadMaxima
-- sea suficiente para el numero de personas solicitado.
-- Es el SP que usa DisponibilidadService en la consulta principal.
-- ============================================================
CREATE OR ALTER PROCEDURE sp_HabitacionesDisponiblesPersonas
    @SedeId         INT,
    @FechaInicio    DATE,
    @FechaFin       DATE,
    @NumeroPersonas INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.Id,
        a.SedeId,
        a.Numero,
        a.Descripcion,
        a.Tipo,
        a.CapacidadMaxima,
        a.TieneCocineta,
        a.TieneBano,
        a.TieneTelevision,
        a.TieneNevera,
        a.TieneTerrazaComedor,
        a.Activo
    FROM Alojamientos a
    WHERE a.SedeId         = @SedeId
      AND a.Activo         = 1
      AND a.CapacidadMaxima >= @NumeroPersonas  -- Solo alojamientos con cupo suficiente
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

-- ============================================================
-- SP 3: sp_ConsultarTarifas
-- Retorna las tarifas vigentes cruzando Tarifas con la Temporada
-- activa en @Fecha, filtrando por sede, personas y tipo de alojamiento.
-- Calcula CostoPersonasAdicionales cuando el grupo supera PersonasMaximas
-- y devuelve ValorNocheTotal = ValorNoche + costo adicional.
-- @TipoAlojamiento es opcional (NULL = todos los tipos).
-- ============================================================
CREATE OR ALTER PROCEDURE sp_ConsultarTarifas
    @SedeId         INT,
    @Fecha          DATE,
    @NumeroPersonas INT,
    @TipoAlojamiento INT = NULL   -- NULL = todos los tipos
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
        -- Personas que superan el maximo base de la tarifa multiplican el costo adicional
        CASE WHEN @NumeroPersonas > t.PersonasMaximas
             THEN (@NumeroPersonas - t.PersonasMaximas) * t.ValorPersonaAdicional
             ELSE 0
        END AS CostoPersonasAdicionales,
        -- Precio final por noche incluyendo personas adicionales
        t.ValorNoche +
        CASE WHEN @NumeroPersonas > t.PersonasMaximas
             THEN (@NumeroPersonas - t.PersonasMaximas) * t.ValorPersonaAdicional
             ELSE 0
        END AS ValorNocheTotal
    FROM Tarifas t
    INNER JOIN Alojamientos a   ON a.Id  = t.AlojamientoId
    INNER JOIN Sedes s          ON s.Id  = a.SedeId
    INNER JOIN Temporadas tp    ON tp.Id = t.TemporadaId
    WHERE a.SedeId              = @SedeId
      AND a.Activo              = 1
      AND tp.FechaInicio       <= @Fecha              -- La temporada debe estar vigente en @Fecha
      AND tp.FechaFin          >= @Fecha
      AND t.PersonasMinimas    <= @NumeroPersonas
      AND t.PersonasMaximas    >= (CASE WHEN @NumeroPersonas < t.PersonasMaximas
                                        THEN @NumeroPersonas
                                        ELSE t.PersonasMaximas END)
      AND (@TipoAlojamiento IS NULL OR a.Tipo = @TipoAlojamiento)
    ORDER BY a.Numero, tp.Tipo;
END
GO

-- ============================================================
-- SP 4: sp_CalcularTarifaReserva
-- Calcula el costo total de una reserva dados los alojamientos
-- seleccionados, fechas, personas y si incluye lavanderia ($18.000).
-- Recibe los IDs como XML: <ids><id>1</id><id>2</id></ids>
-- Devuelve dos result sets:
--   1. Resumen con ValorTotal
--   2. Detalle por alojamiento con subtotales
-- ============================================================
CREATE OR ALTER PROCEDURE sp_CalcularTarifaReserva
    @SedeId          INT,
    @AlojamientosXml XML,          -- <ids><id>1</id><id>2</id></ids>
    @FechaInicio     DATE,
    @FechaFin        DATE,
    @NumeroPersonas  INT,
    @Lavanderia      BIT = 0
AS
BEGIN
    SET NOCOUNT ON;

    -- Numero de noches entre llegada y salida
    DECLARE @NumeroNoches  INT = DATEDIFF(DAY, @FechaInicio, @FechaFin);
    -- Lavanderia tiene costo fijo de $18.000 si se solicita
    DECLARE @CostoLavanderia DECIMAL(18,2) = CASE WHEN @Lavanderia = 1 THEN 18000 ELSE 0 END;

    -- Extrae los IDs de alojamientos del XML a una tabla temporal
    DECLARE @AlojamientosIds TABLE (AlojamientoId INT);
    INSERT INTO @AlojamientosIds
    SELECT node.value('.', 'INT')
    FROM @AlojamientosXml.nodes('/ids/id') AS T(node);

    -- Calcula subtotales por alojamiento usando la tarifa vigente en @FechaInicio
    SELECT
        a.Id            AS AlojamientoId,
        a.Numero        AS NumeroAlojamiento,
        tp.Nombre       AS Temporada,
        t.ValorNoche,
        @NumeroNoches   AS NumeroNoches,
        -- Costo base: tarifa por noche x noches
        t.ValorNoche * @NumeroNoches AS SubtotalAlojamiento,
        -- Costo extra si el grupo supera el maximo de la tarifa
        CASE WHEN @NumeroPersonas > t.PersonasMaximas
             THEN (@NumeroPersonas - t.PersonasMaximas) * t.ValorPersonaAdicional * @NumeroNoches
             ELSE 0
        END             AS SubtotalAdicionales
    INTO #DetalleCalculo
    FROM @AlojamientosIds ai
    INNER JOIN Alojamientos a   ON a.Id  = ai.AlojamientoId
    INNER JOIN Tarifas t        ON t.AlojamientoId = a.Id
    INNER JOIN Temporadas tp    ON tp.Id = t.TemporadaId
    WHERE a.SedeId              = @SedeId
      AND tp.FechaInicio       <= @FechaInicio
      AND tp.FechaFin          >= @FechaFin;

    -- Result set 1: resumen total de la reserva
    SELECT
        COUNT(*)                            AS NumeroHabitaciones,
        @NumeroNoches                       AS NumeroNoches,
        SUM(SubtotalAlojamiento)            AS TotalAlojamientos,
        SUM(SubtotalAdicionales)            AS TotalAdicionales,
        @CostoLavanderia                    AS TotalLavanderia,
        SUM(SubtotalAlojamiento)
            + SUM(SubtotalAdicionales)
            + @CostoLavanderia              AS ValorTotal
    FROM #DetalleCalculo;

    -- Result set 2: desglose por alojamiento
    SELECT * FROM #DetalleCalculo;

    DROP TABLE #DetalleCalculo;
END
GO

PRINT 'Procedimientos almacenados creados correctamente.';
GO
