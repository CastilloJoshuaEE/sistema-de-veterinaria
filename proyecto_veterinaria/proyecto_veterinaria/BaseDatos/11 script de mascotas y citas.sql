USE DB_VidaAnimal;

GO
-- Procedimiento para crear una cita sin mascota específica
CREATE PROCEDURE SP_CREAR_CITA
    @ID_CLIENTE INT,
    @ID_SERVICIO INT,
    @FECHA_HORA DATETIME,
    @OBSERVACIONES VARCHAR(255) = NULL
AS
BEGIN
    -- Verificar disponibilidad de horario
    IF NOT EXISTS (
        SELECT 1 FROM CITA 
        WHERE FECHA_HORA = @FECHA_HORA 
        AND ESTADO = 'PENDIENTE'
    )
    BEGIN
        INSERT INTO CITA (ID_CLIENTE, ID_SERVICIO, FECHA_HORA, OBSERVACIONES)
        VALUES (@ID_CLIENTE, @ID_SERVICIO, @FECHA_HORA, @OBSERVACIONES);
        
        SELECT SCOPE_IDENTITY() AS ID_CITA;
    END
    ELSE
    BEGIN
        SELECT -1 AS ID_CITA; -- Indica que el horario no está disponible
    END
END;
GO

-- Procedimiento para asignar mascotas a una cita
CREATE PROCEDURE SP_ASIGNAR_MASCOTAS_A_CITA
    @ID_CITA INT,
    @IDS_MASCOTAS VARCHAR(MAX) -- Lista separada por comas
AS
BEGIN
    DECLARE @TEMP TABLE (ID_MASCOTA INT);
    
    -- Convertir la lista de IDs a una tabla temporal
    INSERT INTO @TEMP
    SELECT value FROM STRING_SPLIT(@IDS_MASCOTAS, ',');
    
    -- Insertar solo las asignaciones que no existan
    INSERT INTO MASCOTA_CITA (ID_CITA, ID_MASCOTA)
    SELECT @ID_CITA, ID_MASCOTA
    FROM @TEMP T
    WHERE NOT EXISTS (
        SELECT 1 FROM MASCOTA_CITA 
        WHERE ID_CITA = @ID_CITA AND ID_MASCOTA = T.ID_MASCOTA
    );
    
    SELECT @@ROWCOUNT AS ASIGNACIONES_REALIZADAS;
END;
GO

-- Procedimiento para quitar una mascota de una cita
CREATE PROCEDURE SP_QUITAR_MASCOTA_DE_CITA
    @ID_MASCOTA_CITA INT
AS
BEGIN
    DELETE FROM MASCOTA_CITA
    WHERE ID_MASCOTA_CITA = @ID_MASCOTA_CITA;
    
    SELECT @@ROWCOUNT AS FILAS_AFECTADAS;
END;
GO

-- Procedimiento para obtener mascotas asignadas a una cita
CREATE PROCEDURE SP_OBTENER_MASCOTAS_POR_CITA
    @ID_CITA INT
AS
BEGIN
    -- Obtener solo mascotas pendientes de atención (que no tienen atención médica registrada para esta cita)
    SELECT 
        MC.ID_MASCOTA_CITA,
        M.ID_MASCOTA,
        M.NOMBRE,
        M.ESPECIE,
        M.RAZA,
        MC.FECHA_ASIGNACION
    FROM MASCOTA_CITA MC
    INNER JOIN MASCOTA M ON MC.ID_MASCOTA = M.ID_MASCOTA
    WHERE MC.ID_CITA = @ID_CITA
    AND NOT EXISTS (
        SELECT 1 
        FROM ATENCION_MEDICA AM 
        WHERE AM.ID_CITA = @ID_CITA 
        AND AM.ID_MASCOTA = MC.ID_MASCOTA
    )
    ORDER BY M.NOMBRE;
END
GO

-- Procedimiento para obtener mascotas no asignadas a una cita (del mismo cliente)
CREATE PROCEDURE SP_OBTENER_MASCOTAS_NO_ASIGNADAS_CITA
    @ID_CITA INT,
    @ID_CLIENTE INT
AS
BEGIN
    SELECT 
        M.ID_MASCOTA,
        M.NOMBRE,
        M.ESPECIE,
        M.RAZA
    FROM MASCOTA M
    WHERE M.ID_CLIENTE = @ID_CLIENTE
    AND M.ID_MASCOTA NOT IN (
        SELECT ID_MASCOTA 
        FROM MASCOTA_CITA 
        WHERE ID_CITA = @ID_CITA
    )
    ORDER BY M.NOMBRE;
END;
GO

-- Procedimiento para obtener detalles completos de una cita
CREATE PROCEDURE SP_OBTENER_CITA_COMPLETA
    @ID_CITA INT
AS
BEGIN
    -- Datos básicos de la cita
    SELECT 
        C.ID_CITA,
        C.ID_CLIENTE,
        CL.NOMBRE + ' ' + CL.APELLIDO AS NOMBRE_CLIENTE,
        C.ID_SERVICIO,
        S.NOMBRE_SERVICIO,
        C.FECHA_HORA,
        C.ESTADO,
        C.OBSERVACIONES,
        C.FECHA_REGISTRO
    FROM CITA C
    INNER JOIN CLIENTE CL ON C.ID_CLIENTE = CL.ID_CLIENTE
    INNER JOIN SERVICIO S ON C.ID_SERVICIO = S.ID_SERVICIO
    WHERE C.ID_CITA = @ID_CITA;
    
    -- Mascotas asignadas a la cita
    SELECT 
        M.ID_MASCOTA,
        M.NOMBRE,
        M.ESPECIE,
        M.RAZA,
        M.SEXO
    FROM MASCOTA_CITA MC
    INNER JOIN MASCOTA M ON MC.ID_MASCOTA = M.ID_MASCOTA
    WHERE MC.ID_CITA = @ID_CITA;
END;
GO
-- Eliminar una cita y todas sus mascotas asociadas
CREATE PROCEDURE SP_ELIMINAR_CITA_COMPLETA
    @ID_CITA INT
AS
BEGIN
    -- Eliminar las mascotas asignadas a la cita
    DELETE FROM MASCOTA_CITA WHERE ID_CITA = @ID_CITA;

    -- Eliminar la cita
    DELETE FROM CITA WHERE ID_CITA = @ID_CITA;
END;
GO
