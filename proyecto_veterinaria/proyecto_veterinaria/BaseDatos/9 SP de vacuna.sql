USE DB_VidaAnimal;
GO
CREATE PROCEDURE SP_OBTENER_VACUNAS_APLICADAS_POR_MASCOTA
    @ID_MASCOTA INT
AS
BEGIN
    SELECT 
        VA.ID_VACUNA,
        VA.NOMBRE,
        VA.DESCRIPCION,
        VA.FECHA_APLICACION,
        VA.FECHA_PROXIMA
    FROM VACUNA_APLICADA VA
    WHERE VA.ID_MASCOTA = @ID_MASCOTA
    ORDER BY VA.FECHA_APLICACION DESC;
END;
GO

-- Procedimiento para verificar si una vacuna ya fue aplicada a una mascota
CREATE PROCEDURE SP_VERIFICAR_VACUNA_APLICADA
    @ID_MASCOTA INT,
    @NOMBRE_VACUNA VARCHAR(50)
AS
BEGIN
    SELECT TOP 1 
        VA.ID_VACUNA,
        VA.NOMBRE,
        VA.FECHA_APLICACION,
        VA.FECHA_PROXIMA
    FROM VACUNA_APLICADA VA
    WHERE VA.ID_MASCOTA = @ID_MASCOTA
    AND VA.NOMBRE = @NOMBRE_VACUNA
    ORDER BY VA.FECHA_APLICACION DESC;
END;
GO

-- Procedimiento para obtener todas las vacunas disponibles
CREATE PROCEDURE SP_OBTENER_VACUNAS_DISPONIBLES
AS
BEGIN
    -- Lista de vacunas predefinidas en el sistema
    SELECT 
        'Rabia' AS NOMBRE, 
        'Protección contra el virus de la rabia' AS DESCRIPCION, 
        12 AS PERIODO_MESES
    UNION ALL
    SELECT 'Vacuna Séxtuple Canina', 'Moquillo, hepatitis, leptospirosis, parvovirus, parainfluenza', 12
    UNION ALL
    SELECT 'Vacuna Quíntuple Canina', 'Moquillo, hepatitis, leptospirosis, parvovirus', 12
    UNION ALL
    SELECT 'Vacuna Triple Felina', 'Rinotraqueítis, calicivirus y panleucopenia felina', 12
    UNION ALL
    SELECT 'Vacuna Contra Leucemia Felina', 'Protección contra FeLV', 12
    UNION ALL
    SELECT 'Vacuna Contra Bordetella', 'Prevención de la tos de las perreras', 12
    UNION ALL
    SELECT 'Vacuna Contra Parvovirus Canino', 'Protección específica contra parvovirus', 12
    UNION ALL
    SELECT 'Vacuna Contra Moquillo Canino', 'Protección específica contra moquillo', 12
    UNION ALL
    SELECT 'Vacuna Contra Leptospirosis', 'Protección contra serotipos de leptospira', 12
    UNION ALL
    SELECT 'Vacuna Contra Coronavirus Canino', 'Previene la infección por coronavirus canino', 12
    UNION ALL
    SELECT 'Vacuna Contra Panleucopenia Felina', 'Protección específica contra panleucopenia', 12
    UNION ALL
    SELECT 'Vacuna Contra Calicivirus Felino', 'Protección específica contra calicivirus felino', 12
    UNION ALL
    SELECT 'Vacuna Contra Rinotraqueítis Felina', 'Protección específica contra rinotraqueítis felina', 12
    ORDER BY NOMBRE;
END;
GO

-- Procedimiento para registrar una nueva vacuna aplicada
CREATE PROCEDURE SP_REGISTRAR_VACUNA_APLICADA
    @ID_MASCOTA INT,
    @NOMBRE VARCHAR(50),
    @DESCRIPCION VARCHAR(255),
    @PERIODO_MESES INT,
    @FECHA_APLICACION DATE
AS
BEGIN
    DECLARE @FECHA_PROXIMA DATE;
    
    -- Calcular fecha próxima según el período de la vacuna
    SET @FECHA_PROXIMA = DATEADD(MONTH, @PERIODO_MESES, @FECHA_APLICACION);
    
    -- Insertar la vacuna aplicada
    INSERT INTO VACUNA_APLICADA (
        ID_MASCOTA,
        NOMBRE,
        DESCRIPCION,
        PERIODO_MESES,
        FECHA_APLICACION,
        FECHA_PROXIMA
    )
    VALUES (
        @ID_MASCOTA,
        @NOMBRE,
        @DESCRIPCION,
        @PERIODO_MESES,
        @FECHA_APLICACION,
        @FECHA_PROXIMA
    );
    
    -- Retornar el ID de la vacuna aplicada
    SELECT SCOPE_IDENTITY() AS ID_VACUNA;
END;
GO

-- Procedimiento para obtener vacunas próximas a vencer
CREATE PROCEDURE SP_OBTENER_VACUNAS_PROXIMAS_A_VENCER
    @DIAS_ANTICIPACION INT = 30
AS
BEGIN
    SELECT 
        VA.ID_VACUNA,
        M.ID_MASCOTA,
        M.NOMBRE AS NOMBRE_MASCOTA,
        M.ESPECIE,
        VA.NOMBRE AS NOMBRE_VACUNA,
        VA.FECHA_APLICACION,
        VA.FECHA_PROXIMA,
        DATEDIFF(DAY, GETDATE(), VA.FECHA_PROXIMA) AS DIAS_RESTANTES,
        C.ID_CLIENTE,
        C.NOMBRE + ' ' + C.APELLIDO AS NOMBRE_CLIENTE,
        C.TELEFONO,
        C.CORREO_ELECTRONICO
    FROM VACUNA_APLICADA VA
    INNER JOIN MASCOTA M ON VA.ID_MASCOTA = M.ID_MASCOTA
    INNER JOIN CLIENTE C ON M.ID_CLIENTE = C.ID_CLIENTE
    WHERE VA.FECHA_PROXIMA BETWEEN GETDATE() AND DATEADD(DAY, @DIAS_ANTICIPACION, GETDATE())
    ORDER BY VA.FECHA_PROXIMA;
END;
GO

-- Procedimiento para obtener el historial de vacunación de una mascota
CREATE  PROCEDURE SP_OBTENER_HISTORIAL_VACUNACION
    @ID_MASCOTA INT
AS
BEGIN
    SELECT 
        VA.ID_VACUNA,
        VA.NOMBRE,
        VA.DESCRIPCION,
        VA.FECHA_APLICACION,
        VA.FECHA_PROXIMA,
        CASE 
            WHEN VA.FECHA_PROXIMA < GETDATE() THEN 'VENCIDA'
            WHEN DATEDIFF(DAY, GETDATE(), VA.FECHA_PROXIMA) <= 30 THEN 'POR VENCER'
            ELSE 'VIGENTE'
        END AS ESTADO,
        DATEDIFF(DAY, GETDATE(), VA.FECHA_PROXIMA) AS DIAS_RESTANTES
    FROM VACUNA_APLICADA VA
    WHERE VA.ID_MASCOTA = @ID_MASCOTA
    ORDER BY VA.FECHA_APLICACION DESC;
END;
GO
-- Procedimiento para verificar si una vacuna ya fue aplicada a una mascota
CREATE PROCEDURE SP_VERIFICAR_VACUNA_APLICADA_POR_MASCOTA
    @ID_MASCOTA INT,
    @NOMBRE_VACUNA VARCHAR(50)
AS
BEGIN
    SELECT TOP 1 
        VA.ID_VACUNA,
        VA.NOMBRE,
        VA.FECHA_APLICACION,
        VA.FECHA_PROXIMA
    FROM VACUNA_APLICADA VA
    WHERE VA.ID_MASCOTA = @ID_MASCOTA
    AND VA.NOMBRE = @NOMBRE_VACUNA
    ORDER BY VA.FECHA_APLICACION DESC;
END;
GO

-- Procedimiento para actualizar una vacuna aplicada
CREATE PROCEDURE SP_ACTUALIZAR_VACUNA_APLICADA
    @ID_VACUNA INT,
    @NOMBRE VARCHAR(50),
    @DESCRIPCION VARCHAR(255),
    @PERIODO_MESES INT,
    @FECHA_APLICACION DATE,
    @FECHA_PROXIMA DATE
AS
BEGIN
    UPDATE VACUNA_APLICADA
    SET 
        NOMBRE = @NOMBRE,
        DESCRIPCION = @DESCRIPCION,
        PERIODO_MESES = @PERIODO_MESES,
        FECHA_APLICACION = @FECHA_APLICACION,
        FECHA_PROXIMA = @FECHA_PROXIMA
    WHERE ID_VACUNA = @ID_VACUNA;
    
    SELECT @@ROWCOUNT AS FILAS_AFECTADAS;
END;
GO
