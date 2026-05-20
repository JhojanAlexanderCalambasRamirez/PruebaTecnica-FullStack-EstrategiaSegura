-- ============================================================
-- 03_SeedData.sql
-- Inserta los datos iniciales del sistema: sedes, alojamientos,
-- temporadas y tarifas. Totalmente idempotente: cada bloque
-- verifica si los datos ya existen antes de insertar, por lo
-- que puede ejecutarse multiples veces sin duplicar registros.
-- Requiere que las tablas ya existan (ejecutar dotnet run primero).
-- ============================================================

USE SistemaReservas;
GO

-- ============================================================
-- SEDES
-- 6 sedes recreativas (Tipo=1) + 2 edificios de apartamentos (Tipo=2).
-- Se insertan todas en un solo bloque si ninguna existe aun.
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

-- ============================================================
-- ALOJAMIENTOS - VILLETA
-- 8 habitaciones identicas, capacidad 4 personas c/u.
-- Todas con bano, nevera, television y terraza cubierta.
-- ============================================================
DECLARE @VilletaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Recreativa Villeta' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @VilletaId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@VilletaId,'1','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'2','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'3','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'4','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'5','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'6','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'7','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1),
    (@VilletaId,'8','Cama doble y camarote, baño, nevera, televisor y terraza cubierta.',1,4,0,1,1,1,1,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - EL PLACER
-- Aloj 1-4: tipo DosHabitaciones sin cocineta.
-- Cabanas 5-8: tipo DosHabitaciones con cocineta equipada, nevera
--              y terraza comedor (ideales para estancias mas largas).
-- ============================================================
DECLARE @ElPlacerId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Recreativa El Placer' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @ElPlacerId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@ElPlacerId,'1','Dos habitaciones con baño y televisor. Hab 1: cama doble y sencilla. Hab 2: cama sencilla.',          2,4,0,1,1,0,0,1),
    (@ElPlacerId,'2','Dos habitaciones con baño y televisor. Hab 1: cama doble y 4 sencillas. Hab 2: cama doble.',          2,6,0,1,1,0,0,1),
    (@ElPlacerId,'3','Una habitación con cama doble y 2 camas sencillas, baño y televisor.',                                2,4,0,1,1,0,0,1),
    (@ElPlacerId,'4','Dos habitaciones con baño y televisor. Hab 1: cama doble y sencilla. Hab 2: cama sencilla.',          2,4,0,1,1,0,0,1),
    -- Cabanas 5-8: sala con sofa-cama, habitacion, cocineta equipada, nevera, terraza comedor
    (@ElPlacerId,'5','Sala con sofá-cama, habitación con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',2,4,1,1,1,1,1,1),
    (@ElPlacerId,'6','Sala con sofá-cama, habitación con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',2,4,1,1,1,1,1,1),
    (@ElPlacerId,'7','Sala con sofá-cama, habitación con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',2,4,1,1,1,1,1,1),
    (@ElPlacerId,'8','Sala con sofá-cama, habitación con cama doble y sencilla, cocineta, nevera, baño y terraza comedor.',2,4,1,1,1,1,1,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - GONZALO MORANTE
-- 3 alojamientos de DosHabitaciones (cap 6) + 3 de UnaHabitacion (cap 3).
-- Todos tienen cocineta equipada.
-- ============================================================
DECLARE @MoranteId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Gonzalo Morante' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @MoranteId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@MoranteId,'1','Dos habitaciones, cocineta, baño y televisor. Hab 1: 2 camas sencillas + 2 adicionales. Hab 2: cama doble y sencilla.',2,6,1,1,1,0,0,1),
    (@MoranteId,'2','Dos habitaciones, cocineta, baño y televisor. Hab 1: cama doble y auxiliar. Hab 2: 2 camas sencillas + 2 auxiliares.',  2,6,1,1,1,0,0,1),
    (@MoranteId,'3','Dos habitaciones, cocineta, 2 baños, sala comedor y televisor. Hab 1: cama doble. Hab 2: 2 camas sencillas + 2 aux.',  2,6,1,1,1,0,1,1),
    (@MoranteId,'4','Una habitación con cama doble y sencilla, cocineta, baño y televisor.',                                                1,3,1,1,1,0,0,1),
    (@MoranteId,'5','Una habitación con cama doble y sencilla, cocineta, baño, sala con sofá y televisor.',                                 1,3,1,1,1,0,0,1),
    (@MoranteId,'6','Una habitación con cama doble y sencilla, cocineta, baño, sala con sofá y televisor.',                                 1,3,1,1,1,0,0,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - TABLONES
-- Aloj 1-2: UnaHabitacion, cap 4. Aloj 3-4: DosHabitaciones, cap 8.
-- Todos tienen cocineta con nevera y comedor.
-- ============================================================
DECLARE @TablonesId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Tablones' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @TablonesId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@TablonesId,'1','Una habitación con cama doble y camarote, cocineta con nevera, baño, televisor y comedor.',                              1,4,1,1,1,1,1,1),
    (@TablonesId,'2','Una habitación con cama doble y camarote, cocineta con nevera, baño, televisor y comedor.',                              1,4,1,1,1,1,1,1),
    (@TablonesId,'3','Dos habitaciones (hab 1: cama doble y camarote; hab 2: 2 camarotes), sala de estar, cocineta, baño y televisor.',        2,8,1,1,1,0,1,1),
    (@TablonesId,'4','Dos habitaciones (hab 1: cama doble y camarote; hab 2: 2 camarotes), sala de estar, cocineta, baño y televisor.',        2,8,1,1,1,0,1,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - MANGURUMA
-- Aloj 1-3: originales, sin cocineta.
-- Aloj 4-11: bloque nuevo con cocina, nevera y terraza-comedor.
-- ============================================================
DECLARE @MangurumaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Manguruma' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @MangurumaId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    -- Alojamientos originales 1-3 (sin cocineta)
    (@MangurumaId,'1', 'Cama doble y camarote, baño y terraza, televisor.',                                           1,4,0,1,1,0,1,1),
    (@MangurumaId,'2', 'Cama doble, camarote y sofá-cama, baño y terraza, televisor.',                                1,5,0,1,1,0,1,1),
    (@MangurumaId,'3', 'Cama doble, camarote y sofá-cama, baño y terraza, televisor.',                                1,5,0,1,1,0,1,1),
    -- Bloque Nuevo 4-11: cocina completa, nevera, terraza-comedor
    (@MangurumaId,'4', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'5', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'6', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'7', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'8', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'9', 'Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'10','Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1),
    (@MangurumaId,'11','Dos camas gemelas y camarote, cocina, nevera, baño, terraza-comedor y televisor.',             1,4,1,1,1,1,1,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - FEDERMAN
-- 4 habitaciones con acceso a zonas comunes (zona humeda, gimnasio).
-- ============================================================
DECLARE @FedermanId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Sede Federman' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @FedermanId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@FedermanId,'1','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1),
    (@FedermanId,'2','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1),
    (@FedermanId,'3','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1),
    (@FedermanId,'4','Habitación con baño. Acceso a zona húmeda, gimnasio y servicios recreativos.',1,4,0,1,1,0,0,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - SURAMERICANA
-- 5 habitaciones individuales. Hab 1-4: 2 personas. Hab 5: 1 persona.
-- Las tarifas se diferencian por numero de personas (no por temporada).
-- ============================================================
DECLARE @SuramericanaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Suramericana' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @SuramericanaId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@SuramericanaId,'1','2 camas sencillas, baño privado.',1,2,0,1,0,0,0,1),
    (@SuramericanaId,'2','2 camas sencillas.',              1,2,0,0,0,0,0,1),
    (@SuramericanaId,'3','2 camas sencillas.',              1,2,0,0,0,0,0,1),
    (@SuramericanaId,'4','2 camas sencillas.',              1,2,0,0,0,0,0,1),
    (@SuramericanaId,'5','1 cama sencilla, baño privado.',  1,1,0,1,0,0,0,1);
END
GO

-- ============================================================
-- ALOJAMIENTOS - REINA 1 SANTA MARTA
-- 3 apartamentos completos con cocina, sala y parqueadero.
-- Ap 202: 3 hab, 2 banos, cap 8. Ap 301/401: 2 hab, 1 bano, cap 6.
-- ============================================================
DECLARE @SantaMartaId INT = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Reina 1' ORDER BY Id);
IF NOT EXISTS (SELECT 1 FROM Alojamientos WHERE SedeId = @SantaMartaId)
BEGIN
    INSERT INTO Alojamientos (SedeId,Numero,Descripcion,Tipo,CapacidadMaxima,TieneCocineta,TieneBano,TieneTelevision,TieneNevera,TieneTerrazaComedor,Activo) VALUES
    (@SantaMartaId,'202','Sala comedor, cocina, 2 baños, 3 habitaciones y parqueadero.',3,8,1,1,0,0,0,1),
    (@SantaMartaId,'301','Sala comedor, cocina, 1 baño, 2 habitaciones y parqueadero.' ,3,6,1,1,0,0,0,1),
    (@SantaMartaId,'401','Sala comedor, cocina, 1 baño, 2 habitaciones y parqueadero.' ,3,6,1,1,0,0,0,1);
END
GO

-- ============================================================
-- TEMPORADAS (idempotente por nombre - cubre 2024 a 2027)
-- Se insertan solo las que no existan por nombre.
-- Tipo 1=BajaTemporada | 2=AltaTemporada | 3=EspecialLunesJueves
-- Cubrir hasta 2027 garantiza que el sistema funcione sin
-- necesidad de ejecutar este script de nuevo en esos anos.
-- ============================================================
INSERT INTO Temporadas (Nombre, Tipo, FechaInicio, FechaFin)
SELECT v.Nombre, v.Tipo, CAST(v.FI AS DATE), CAST(v.FF AS DATE)
FROM (VALUES
    ('Baja Temporada 2024',     1, '2024-01-01', '2024-06-14'),
    ('Alta Temporada 2024',     2, '2024-06-15', '2024-08-15'),
    ('Baja Temporada 2024 II',  1, '2024-08-16', '2024-11-29'),
    ('Alta Temporada Dic 2024', 2, '2024-11-30', '2024-12-31'),
    ('Especial Lun-Jue 2024',   3, '2024-01-01', '2024-12-31'),
    ('Baja Temporada 2025',     1, '2025-01-15', '2025-06-14'),
    ('Alta Temporada 2025',     2, '2025-06-15', '2025-08-15'),
    ('Baja Temporada 2025 II',  1, '2025-08-16', '2025-11-29'),
    ('Alta Temporada Dic 2025', 2, '2025-11-30', '2025-12-31'),
    ('Especial Lun-Jue 2025',   3, '2025-01-01', '2025-12-31'),
    ('Baja Temporada 2026',     1, '2026-01-15', '2026-06-14'),
    ('Alta Temporada 2026',     2, '2026-06-15', '2026-08-15'),
    ('Baja Temporada 2026 II',  1, '2026-08-16', '2026-11-29'),
    ('Alta Temporada Dic 2026', 2, '2026-11-30', '2026-12-31'),
    ('Especial Lun-Jue 2026',   3, '2026-01-01', '2026-12-31'),
    ('Baja Temporada 2027',     1, '2027-01-15', '2027-06-14'),
    ('Alta Temporada 2027',     2, '2027-06-15', '2027-08-15'),
    ('Baja Temporada 2027 II',  1, '2027-08-16', '2027-11-29'),
    ('Alta Temporada Dic 2027', 2, '2027-11-30', '2027-12-31'),
    ('Especial Lun-Jue 2027',   3, '2027-01-01', '2027-12-31')
) AS v(Nombre, Tipo, FI, FF)
WHERE NOT EXISTS (SELECT 1 FROM Temporadas WHERE Nombre = v.Nombre);
GO

-- ============================================================
-- TARIFAS - SEDES RECREATIVAS (todas las sedes con Tipo=1)
-- UnaHabitacion (Tipo=1): $70.000 ordinario | $27.000 especial lun-jue
-- DosHabitaciones (Tipo=2): $90.000 ordinario | $37.000 especial lun-jue
-- Persona adicional: $16.000 ordinario | $11.000 especial
-- PersonasMaximas = CapacidadMaxima de cada alojamiento (variable por sede)
-- El WHERE NOT EXISTS evita duplicados al re-ejecutar el script.
-- ============================================================
-- Tarifas para alojamientos de UnaHabitacion en todas las sedes recreativas
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1, a.CapacidadMaxima,
    CASE t.Tipo WHEN 3 THEN 27000 ELSE 70000 END,   -- Especial lun-jue tiene tarifa reducida
    CASE t.Tipo WHEN 3 THEN 11000 ELSE 16000 END
FROM Alojamientos a
CROSS JOIN Temporadas t
WHERE a.SedeId IN (SELECT Id FROM Sedes WHERE Tipo = 1)  -- Solo sedes recreativas
  AND a.Tipo = 1
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id);

-- Tarifas para alojamientos de DosHabitaciones en todas las sedes recreativas
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1, a.CapacidadMaxima,
    CASE t.Tipo WHEN 3 THEN 37000 ELSE 90000 END,
    CASE t.Tipo WHEN 3 THEN 11000 ELSE 16000 END
FROM Alojamientos a
CROSS JOIN Temporadas t
WHERE a.SedeId IN (SELECT Id FROM Sedes WHERE Tipo = 1)
  AND a.Tipo = 2
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id);
GO

-- ============================================================
-- TARIFAS - REINA 1 SANTA MARTA
-- Ap 301/401 (cap 6): Baja $89.000 | Alta $124.000
-- Ap 202    (cap 8): Baja $103.000 | Alta $143.000
-- No tienen tarifa especial lun-jue (t.Tipo != 3).
-- Lavanderia de $18.000 es adicional (calculada en el SP).
-- ============================================================
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1,
    CASE a.Numero WHEN '202' THEN 8 ELSE 6 END,    -- PersonasMaximas segun el apartamento
    CASE t.Tipo WHEN 2 THEN (CASE a.Numero WHEN '202' THEN 143000 ELSE 124000 END)
                ELSE        (CASE a.Numero WHEN '202' THEN 103000 ELSE  89000 END)
    END, 0                                          -- Sin costo por persona adicional
FROM Alojamientos a
CROSS JOIN Temporadas t
WHERE a.SedeId = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Reina 1' ORDER BY Id)
  AND t.Tipo != 3                                   -- Sin tarifa especial lun-jue
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id);
GO

-- ============================================================
-- TARIFAS - SURAMERICANA
-- La tarifa varia por numero de personas, no por temporada.
-- 1 persona:  $63.000/noche
-- 2 personas: $75.000/noche (solo habitaciones con cap >= 2)
-- No tienen tarifa especial lun-jue.
-- Se insertan dos rangos separados para distinguir 1 y 2 personas.
-- ============================================================
-- Rango de 1 persona para todas las habitaciones
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 1, 1, 63000, 0
FROM Alojamientos a
CROSS JOIN Temporadas t
WHERE a.SedeId = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Suramericana' ORDER BY Id)
  AND t.Tipo != 3
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id AND PersonasMaximas = 1);

-- Rango de 2 personas solo para habitaciones que admiten 2 personas
INSERT INTO Tarifas (AlojamientoId,TemporadaId,PersonasMinimas,PersonasMaximas,ValorNoche,ValorPersonaAdicional)
SELECT a.Id, t.Id, 2, 2, 75000, 0
FROM Alojamientos a
CROSS JOIN Temporadas t
WHERE a.SedeId = (SELECT TOP 1 Id FROM Sedes WHERE Nombre = 'Edificio Suramericana' ORDER BY Id)
  AND a.CapacidadMaxima >= 2
  AND t.Tipo != 3
  AND NOT EXISTS (SELECT 1 FROM Tarifas WHERE AlojamientoId = a.Id AND TemporadaId = t.Id AND PersonasMaximas = 2);
GO

PRINT 'Datos iniciales cargados correctamente.';
GO
