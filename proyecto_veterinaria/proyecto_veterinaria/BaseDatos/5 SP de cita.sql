USE DB_VidaAnimal;
GO
-- Procedimiento para agendar una cita
CREATE PROCEDURE SP_AGENDAR_CITA
    @ID_CLIENTE INT,
    @ID_SERVICIO INT,
    @FECHA_HORA DATETIME,
    @OBSERVACIONES VARCHAR(255) = NULL,
    @IDS_MASCOTAS VARCHAR(MAX) = NULL
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Verificar disponibilidad de horario
        IF EXISTS (
            SELECT 1 FROM CITA 
            WHERE FECHA_HORA = @FECHA_HORA 
            AND ESTADO = 'PENDIENTE'
        )
        BEGIN
            ROLLBACK;
            SELECT -1 AS ID_CITA; -- Horario no disponible
            RETURN;
        END
        
        -- Crear la cita
        INSERT INTO CITA (ID_CLIENTE, ID_SERVICIO, FECHA_HORA, OBSERVACIONES)
        VALUES (@ID_CLIENTE, @ID_SERVICIO, @FECHA_HORA, @OBSERVACIONES);
        
        DECLARE @ID_CITA INT = SCOPE_IDENTITY();
        
        -- Asignar mascotas si se proporcionaron
        IF @IDS_MASCOTAS IS NOT NULL AND @IDS_MASCOTAS <> ''
        BEGIN
            DECLARE @TEMP TABLE (ID_MASCOTA INT);
            
            -- Convertir la lista de IDs a una tabla temporal
            INSERT INTO @TEMP
            SELECT value FROM STRING_SPLIT(@IDS_MASCOTAS, ',');
            
            -- Insertar las asignaciones
            INSERT INTO MASCOTA_CITA (ID_CITA, ID_MASCOTA)
            SELECT @ID_CITA, ID_MASCOTA
            FROM @TEMP T
            WHERE EXISTS (SELECT 1 FROM MASCOTA WHERE ID_MASCOTA = T.ID_MASCOTA AND ID_CLIENTE = @ID_CLIENTE);
        END
        
        COMMIT;
        SELECT @ID_CITA AS ID_CITA;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SELECT -2 AS ID_CITA; -- Error general
    END CATCH
END;
GO

-- Procedimiento para obtener citas por fecha
CREATE PROCEDURE SP_OBTENER_CITAS_POR_FECHA
    @FECHA DATE
AS
BEGIN
    SELECT 
        C.ID_CITA,
        C.ID_CLIENTE,
        CONCAT(CL.NOMBRE, ' ', CL.APELLIDO) AS NOMBRE_CLIENTE,
        M.ID_MASCOTA,
        M.NOMBRE AS NOMBRE_MASCOTA,
        C.ID_SERVICIO,
        S.NOMBRE_SERVICIO,
        C.FECHA_HORA,
        C.ESTADO,
        C.OBSERVACIONES
    FROM CITA C
    INNER JOIN CLIENTE CL ON C.ID_CLIENTE = CL.ID_CLIENTE
    INNER JOIN MASCOTA_CITA MC ON C.ID_CITA = MC.ID_CITA
    INNER JOIN MASCOTA M ON MC.ID_MASCOTA = M.ID_MASCOTA
    INNER JOIN SERVICIO S ON C.ID_SERVICIO = S.ID_SERVICIO
    WHERE CONVERT(DATE, C.FECHA_HORA) = @FECHA
    ORDER BY C.FECHA_HORA;
END;

GO
CREATE PROCEDURE SP_CANCELAR_CITA
    @ID_CITA INT,
    @MOTIVO VARCHAR(255) = NULL
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        
        UPDATE CITA
        SET ESTADO = 'CANCELADA',
            OBSERVACIONES = ISNULL(OBSERVACIONES + ' | ', '') + 'Cancelación: ' + ISNULL(@MOTIVO, 'Sin motivo especificado')
        WHERE ID_CITA = @ID_CITA;
        
        IF @@ROWCOUNT > 0
        BEGIN
            COMMIT TRANSACTION;
            SELECT 1 AS RESULTADO;
        END
        ELSE
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT 0 AS RESULTADO;
        END
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 0 AS RESULTADO;
    END CATCH
END;
GO
CREATE PROCEDURE SP_ACTUALIZAR_CITA_COMPLETA
    @ID_CITA INT,
    @ID_CLIENTE INT,
    @ID_SERVICIO INT,
    @FECHA_HORA DATETIME,
    @ESTADO VARCHAR(20),
    @OBSERVACIONES VARCHAR(255),
    @IDS_MASCOTAS VARCHAR(MAX) = NULL
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        
        -- Actualizar datos básicos de la cita
        UPDATE CITA
        SET 
            ID_CLIENTE = @ID_CLIENTE,
            ID_SERVICIO = @ID_SERVICIO,
            FECHA_HORA = @FECHA_HORA,
            ESTADO = @ESTADO,
            OBSERVACIONES = @OBSERVACIONES
        WHERE ID_CITA = @ID_CITA;
        
        -- Si se proporcionaron mascotas, actualizar las asignaciones
        IF @IDS_MASCOTAS IS NOT NULL
        BEGIN
            -- Eliminar asignaciones anteriores
            DELETE FROM MASCOTA_CITA WHERE ID_CITA = @ID_CITA;
            
            -- Insertar nuevas asignaciones
            DECLARE @TEMP TABLE (ID_MASCOTA INT);
            INSERT INTO @TEMP
            SELECT value FROM STRING_SPLIT(@IDS_MASCOTAS, ',');
            
            INSERT INTO MASCOTA_CITA (ID_CITA, ID_MASCOTA)
            SELECT @ID_CITA, ID_MASCOTA
            FROM @TEMP T
            WHERE EXISTS (SELECT 1 FROM MASCOTA WHERE ID_MASCOTA = T.ID_MASCOTA AND ID_CLIENTE = @ID_CLIENTE);
        END
        
        COMMIT;
        SELECT 1 AS RESULTADO;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        SELECT 0 AS RESULTADO;
    END CATCH
END;
GO
CREATE PROCEDURE SP_OBTENER_TODAS_LAS_CITAS
AS
BEGIN
    SELECT 
        C.ID_CITA,
        C.ID_CLIENTE,
        CONCAT(CL.NOMBRE, ' ', CL.APELLIDO) AS NOMBRE_CLIENTE,
        M.ID_MASCOTA,
        M.NOMBRE AS NOMBRE_MASCOTA,
        C.ID_SERVICIO,
        S.NOMBRE_SERVICIO,
        C.FECHA_HORA,
        C.ESTADO,
        C.OBSERVACIONES
    FROM CITA C
    INNER JOIN CLIENTE CL ON C.ID_CLIENTE = CL.ID_CLIENTE
    INNER JOIN MASCOTA_CITA MC ON C.ID_CITA = MC.ID_CITA
    INNER JOIN MASCOTA M ON MC.ID_MASCOTA = M.ID_MASCOTA
    INNER JOIN SERVICIO S ON C.ID_SERVICIO = S.ID_SERVICIO
    ORDER BY C.FECHA_HORA DESC;
END;

GO
CREATE PROCEDURE SP_ACTUALIZAR_ESTADO_CITA
    @ID_CITA INT,
    @ESTADO VARCHAR(20)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        
        UPDATE CITA
        SET ESTADO = @ESTADO
        WHERE ID_CITA = @ID_CITA;
        
        IF @@ROWCOUNT > 0
        BEGIN
            COMMIT TRANSACTION;
            SELECT 1 AS RESULTADO;
        END
        ELSE
        BEGIN
            ROLLBACK TRANSACTION;
            SELECT 0 AS RESULTADO;
        END
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SELECT 0 AS RESULTADO;
    END CATCH
END;
GO
CREATE PROCEDURE SP_VERIFICAR_MASCOTAS_PENDIENTES
    @ID_CITA INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Contar mascotas asignadas a la cita
    DECLARE @TotalMascotas INT;
    SELECT @TotalMascotas = COUNT(*) 
    FROM MASCOTA_CITA 
    WHERE ID_CITA = @ID_CITA;
    
    -- Contar mascotas atendidas en esta cita
    DECLARE @MascotasAtendidas INT;
    SELECT @MascotasAtendidas = COUNT(DISTINCT AM.ID_MASCOTA)
    FROM ATENCION_MEDICA AM
    WHERE AM.ID_CITA = @ID_CITA;
    
    -- Si hay mascotas sin atender, devolverlas
    IF @MascotasAtendidas < @TotalMascotas
    BEGIN
        SELECT 
            MC.ID_MASCOTA, 
            M.NOMBRE,
            M.ESPECIE,
            M.RAZA
        FROM MASCOTA_CITA MC
        INNER JOIN MASCOTA M ON MC.ID_MASCOTA = M.ID_MASCOTA
        WHERE MC.ID_CITA = @ID_CITA
        AND NOT EXISTS (
            SELECT 1 
            FROM ATENCION_MEDICA AM 
            WHERE AM.ID_CITA = @ID_CITA 
            AND AM.ID_MASCOTA = MC.ID_MASCOTA
        );
        
        RETURN 1; -- Hay mascotas pendientes
    END
    
    RETURN 0; -- Todas las mascotas atendidas
END;
GO
CREATE PROCEDURE SP_OBTENER_ATENCIONES_POR_MASCOTA_CITA
    @ID_MASCOTA INT,
    @ID_CITA INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        AM.ID_ATENCION_MEDICA,
        AM.FECHA,
        AM.DIAGNOSTICO,
        AM.TRATAMIENTO,
        AM.OBSERVACIONES,
        V.NOMBRE + ' ' + V.APELLIDO AS VETERINARIO
    FROM ATENCION_MEDICA AM
    INNER JOIN VETERINARIO V ON AM.ID_VETERINARIO = V.ID_VETERINARIO
    WHERE AM.ID_MASCOTA = @ID_MASCOTA
    AND AM.ID_CITA = @ID_CITA
    ORDER BY AM.FECHA DESC;
END;
GO
CREATE TRIGGER TR_ACTUALIZAR_MASCOTAS_PENDIENTES
ON ATENCION_MEDICA
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Obtener citas afectadas
    DECLARE @CitasAfectadas TABLE (ID_CITA INT);
    
    INSERT INTO @CitasAfectadas
    SELECT DISTINCT ID_CITA FROM inserted
    UNION
    SELECT DISTINCT ID_CITA FROM deleted;
    
    -- Actualizar estado de citas basado en mascotas pendientes
    UPDATE C
    SET ESTADO = CASE 
        WHEN EXISTS (
            SELECT 1 
            FROM MASCOTA_CITA MC
            WHERE MC.ID_CITA = C.ID_CITA
            AND NOT EXISTS (
                SELECT 1 
                FROM ATENCION_MEDICA AM 
                WHERE AM.ID_CITA = MC.ID_CITA 
                AND AM.ID_MASCOTA = MC.ID_MASCOTA
            )
        ) THEN 'PENDIENTE'
        ELSE 'COMPLETADA'
    END
    FROM CITA C
    INNER JOIN @CitasAfectadas CA ON C.ID_CITA = CA.ID_CITA;
END
GO
CREATE TRIGGER TR_ACTUALIZAR_ESTADO_CITA
ON ATENCION_MEDICA
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @ID_CITA INT;
    
    -- Obtener ID_CITA de los registros afectados
    IF EXISTS (SELECT 1 FROM inserted)
        SELECT @ID_CITA = ID_CITA FROM inserted;
    ELSE IF EXISTS (SELECT 1 FROM deleted)
        SELECT @ID_CITA = ID_CITA FROM deleted;
    
    IF @ID_CITA IS NOT NULL
    BEGIN
        -- Verificar si todas las mascotas tienen atención médica
        DECLARE @TotalMascotas INT, @MascotasAtendidas INT;
        
        SELECT @TotalMascotas = COUNT(*) 
        FROM MASCOTA_CITA 
        WHERE ID_CITA = @ID_CITA;
        
        SELECT @MascotasAtendidas = COUNT(DISTINCT ID_MASCOTA)
        FROM ATENCION_MEDICA
        WHERE ID_CITA = @ID_CITA;
        
        -- Actualizar estado de la cita
        IF @MascotasAtendidas >= @TotalMascotas
        BEGIN
            UPDATE CITA 
            SET ESTADO = 'COMPLETADA'
            WHERE ID_CITA = @ID_CITA AND ESTADO <> 'COMPLETADA';
        END
        ELSE
        BEGIN
            UPDATE CITA 
            SET ESTADO = 'PENDIENTE'
            WHERE ID_CITA = @ID_CITA AND ESTADO <> 'PENDIENTE';
        END
    END
END;
GO
CREATE PROCEDURE SP_OBTENER_MASCOTAS_PENDIENTES_POR_CITA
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