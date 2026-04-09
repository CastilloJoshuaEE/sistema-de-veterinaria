USE DB_VidaAnimal;
GO

-- 1. Insertar usuario
INSERT INTO USUARIO (NOMBRE_USUARIO, CONTRASENA, CORREO_ELECTRONICO, ROL)
VALUES 
('JUAN', '1234segura1', 'juan@email.com', 'ADMINISTRADOR');
GO
INSERT INTO USUARIO (NOMBRE_USUARIO, CONTRASENA, CORREO_ELECTRONICO, ROL)
VALUES 
('MARCO', '1234marco2', 'marco@email.com', 'ADMINISTRADOR');
GO
INSERT INTO USUARIO (NOMBRE_USUARIO, CONTRASENA, CORREO_ELECTRONICO, ROL)
VALUES 
('MALCOLM', '1234MALCOLM3', 'malcolm@hotmail.com', 'ADMINISTRADOR');
GO
-- 2. Especialidades veterinarias (debe ir antes de veterinarios)
INSERT INTO ESPECIALIDAD_VETERINARIA (NOMBRE_ESPECIALIDAD) VALUES
('Medicina General'),
('Cirugía Veterinaria'),
('Dermatología'),
('Cardiología'),
('Odontología'),
('Oftalmología'),
('Neurología'),
('Urgencias'),
('Nutrición'),
('Vacunación y Desparasitación');
GO

-- 3. Verificar que las especialidades se insertaron correctamente
DECLARE @EspecialidadesCount INT;
SELECT @EspecialidadesCount = COUNT(*) FROM ESPECIALIDAD_VETERINARIA;

IF @EspecialidadesCount = 0
BEGIN
    RAISERROR('No se insertaron las especialidades veterinarias', 16, 1);
    RETURN;
END
ELSE
BEGIN
    PRINT CONCAT('Se insertaron ', @EspecialidadesCount, ' especialidades veterinarias');
END
GO

-- 4. Verificar IDs de especialidades antes de insertar veterinarios
DECLARE @MinEspecialidadID INT, @MaxEspecialidadID INT;
SELECT @MinEspecialidadID = MIN(ID_ESPECIALIDAD), @MaxEspecialidadID = MAX(ID_ESPECIALIDAD) 
FROM ESPECIALIDAD_VETERINARIA;

PRINT CONCAT('Rango de IDs de especialidades: ', @MinEspecialidadID, ' - ', @MaxEspecialidadID);
GO

-- 5. Veterinarios (usando solo IDs de especialidades existentes)
BEGIN TRY
    INSERT INTO VETERINARIO (CEDULA, NOMBRE, APELLIDO, TELEFONO, PAGO_MENSUAL, DIRECCION, CORREO_ELECTRONICO, ID_ESPECIALIDAD)
    VALUES
    ('1010101010', 'Carlos',    'Jiménez',  '0991112233',  900.00, 'Quito Norte',           'cjimenez@hotmail.com',  1),
    ('2020202020', 'Elena',     'Vera',     '0992223344', 1300.00, 'Quito Sur',             'evera@hotmail.com',     2),
    ('3030303030', 'Luis',      'Chávez',   '0993334455', 1100.00, 'Guayaquil Centro',      'lchavez@hotmail.com',   3),
    ('4040404040', 'Patricia',  'Ortega',   '0994445566',  950.00, 'Cuenca Norte',          'portega@hotmail.com',   4),
    ('5050505050', 'Andrés',    'Morales',  '0995556677',  970.00, 'Quito',                 'amorales@hotmail.com',  5),
    ('6060606060', 'Lorena',    'Mejía',    '0996667788',  920.00, 'Loja',                  'lmejia@hotmail.com',    6),
    ('7070707070', 'Jorge',     'Vega',     '0997778899', 1000.00, 'Riobamba',              'jvega@hotmail.com',     7),
    ('8080808080', 'Silvia',    'González', '0998889900', 1400.00, 'Ambato',                'sgonzalez@hotmail.com', 8),
    ('9090909090', 'Mario',     'Castro',   '0999990011',  880.00, 'Ibarra',                'mcastro@hotmail.com',   9),
    ('1111111111', 'Daniela',   'Pérez',    '0990001122',  870.00, 'Manta',                 'dperez@hotmail.com',   10);
    
    PRINT 'Veterinarios insertados correctamente';
END TRY
BEGIN CATCH
    PRINT 'Error al insertar veterinarios: ' + ERROR_MESSAGE();
    PRINT 'Verifique que las especialidades con IDs del 1 al 10 existen';
    
    -- Mostrar las especialidades existentes
    SELECT ID_ESPECIALIDAD, NOMBRE_ESPECIALIDAD 
    FROM ESPECIALIDAD_VETERINARIA
    ORDER BY ID_ESPECIALIDAD;
    
    RETURN;
END CATCH;
GO

-- 6. Clientes
INSERT INTO CLIENTE (CEDULA, NOMBRE, APELLIDO, TELEFONO, DIRECCION, CORREO_ELECTRONICO)
VALUES 
('1234567890', 'Ana', 'Ramírez', '0987654321', 'Av. Siempre Viva 123', 'ana.ramirez@email.com');
GO

-- 7. Medicamentos
INSERT INTO MEDICAMENTO (NOMBRE, DESCRIPCION, PRECIO, STOCK)
VALUES
('Amoxicilina', 'Antibiótico de amplio espectro',  8.50, 100),
('Ivermectina',  'Antiparasitario interno y externo', 5.75, 200),
('Carprofeno',   'Analgésico y antiinflamatorio',    12.00, 75),
('Enrofloxacina','Antibacteriano veterinario',       10.00, 90),
('Prednisolona', 'Antiinflamatorio corticosteroide', 6.50,  80),
('Metronidazol','Antiparasitario y antibacteriano',  7.20, 120),
('Meloxicam',    'Analgésico para dolor e inflamación',9.80,100),
('Ciprofloxacina','Antibiótico bactericida',         6.90, 150),
('Suero Ringer Lactato','Solución electrolítica',   4.00,  50),
('Ketamina',     'Anestésico general para cirugías',18.00, 60);
GO

-- 8. Instrumentos médicos
INSERT INTO INSTRUMENTO_MEDICO (NOMBRE, DESCRIPCION, COSTO_USO)
VALUES
('Estetoscopio',        'Para auscultación cardíaca y pulmonar', 0.50),
('Termómetro Digital',   'Medición de temperatura corporal',       0.30),
('Bisturí',              'Corte durante cirugías o procedimientos',1.00),
('Pinzas Hemostáticas',  'Detención de sangrado',                  0.80),
('Jeringuilla',          'Aplicación de medicamentos o vacunas',    0.20),
('Tijeras Quirúrgicas',  'Corte de tejidos o vendas',              0.40),
('Lámpara de Exploración','Iluminación durante exámenes',           0.60),
('Otoscopio',            'Exploración de canal auditivo',           0.70),
('Balanza Digital',      'Medición de peso del animal',             0.25),
('Microscopio',          'Análisis de muestras biológicas',         2.00);
GO

-- 9. Servicios (incluyendo el servicio de VACUNA)
INSERT INTO SERVICIO (NOMBRE_SERVICIO, DESCRIPCION, PRECIO, DURACION_ESTIMADA, ESTADO)
VALUES
('Consulta General de Salud',   'Revisión general de salud',       25.00, 30, 1),
('Cirugía de Esterilización',   'Esterilización quirúrgica',      100.00, 90, 1),
('VACUNA',                     'El veterinario lo aplicará',    10.00, 10, 1),
('Tratamiento Pulgas/Garrapatas','Desparasitación externa',        15.00, 20, 1),
('Consulta Dolor o Lesión',     'Evaluación de dolor',             30.00, 30, 1),
('Desparasitación Interna',     'Eliminar parásitos intestinales', 12.00, 15, 1),
('Limpieza Dental',             'Limpieza y revisión dental',      40.00, 45, 1),
('Consulta Dermatológica',      'Enfermedades de la piel',         35.00, 30, 1),
('Control Nutricional',         'Asesoramiento alimenticio',       20.00, 20, 1),
('Emergencia Veterinaria',      'Atención fuera de horario',       50.00, 60, 1);
GO

-- Verificar que los servicios se insertaron correctamente
DECLARE @ServiciosCount INT;
SELECT @ServiciosCount = COUNT(*) FROM SERVICIO;

IF @ServiciosCount = 0
BEGIN
    RAISERROR('No se insertaron los servicios', 16, 1);
    RETURN;
END
ELSE
BEGIN
    PRINT CONCAT('Se insertaron ', @ServiciosCount, ' servicios');
    
    -- Mostrar los servicios insertados con sus IDs
    SELECT ID_SERVICIO, NOMBRE_SERVICIO 
    FROM SERVICIO
    ORDER BY ID_SERVICIO;
END
GO

-- 10. Asignar servicios a veterinarios (con verificación completa)
BEGIN TRY
    -- Verificar que todos los servicios y veterinarios referenciados existen
    IF NOT EXISTS (SELECT 1 FROM SERVICIO WHERE ID_SERVICIO IN (1,2,3,4,5,6,7,8,9,10))
    BEGIN
        RAISERROR('Faltan algunos servicios requeridos', 16, 1);
        RETURN;
    END
    
    IF NOT EXISTS (SELECT 1 FROM VETERINARIO WHERE ID_VETERINARIO IN (1,2,3,4,5,6,7,8,9,10))
    BEGIN
        RAISERROR('Faltan algunos veterinarios requeridos', 16, 1);
        RETURN;
    END
    
    -- Insertar las asignaciones
    INSERT INTO SERVICIO_VETERINARIO (ID_SERVICIO, ID_VETERINARIO)
    VALUES
    (1, 1),
    (2, 2),
    (8, 3),
    (4, 4),
    (7, 5),
    (6, 6),
    (5, 7),
    (10,8),
    (9, 9),
    (3, 10); -- Asignar servicio de Vacunas al veterinario con especialidad en Vacunación
    
    PRINT 'Servicios asignados correctamente a veterinarios';
    
    -- Mostrar las asignaciones realizadas
    SELECT 
        SV.ID_SERVICIO_VETERINARIO,
        S.NOMBRE_SERVICIO,
        V.NOMBRE + ' ' + V.APELLIDO AS VETERINARIO
    FROM SERVICIO_VETERINARIO SV
    JOIN SERVICIO S ON SV.ID_SERVICIO = S.ID_SERVICIO
    JOIN VETERINARIO V ON SV.ID_VETERINARIO = V.ID_VETERINARIO;
END TRY
BEGIN CATCH
    PRINT 'Error al asignar servicios a veterinarios: ' + ERROR_MESSAGE();
    
    -- Mostrar servicios y veterinarios disponibles
    PRINT 'Servicios disponibles:';
    SELECT ID_SERVICIO, NOMBRE_SERVICIO FROM SERVICIO;
    
    PRINT 'Veterinarios disponibles:';
    SELECT ID_VETERINARIO, NOMBRE, APELLIDO FROM VETERINARIO;
END CATCH;
GO

-- Bloque principal con todas las operaciones relacionadas
BEGIN TRY
    BEGIN TRANSACTION;
    
    -- Declarar variables que se usarán en múltiples inserciones
    DECLARE @ID_CLIENTE INT, @ID_MASCOTA INT, @ID_CITA INT, @ID_ATENCION INT, 
            @ID_METODO_PAGO INT, @ID_FACTURA INT, @ID_VACUNA INT;
    
    -- 11. Obtener ID_CLIENTE
    SELECT @ID_CLIENTE = ID_CLIENTE FROM CLIENTE WHERE CEDULA = '1234567890';
    
    IF @ID_CLIENTE IS NULL
    BEGIN
        RAISERROR('No se encontró el cliente con cédula 1234567890', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- 12. Insertar mascota
    INSERT INTO MASCOTA (ID_CLIENTE, NOMBRE, ESPECIE, RAZA, SEXO, FECHA_NACIMIENTO, PESO, COLOR)
    VALUES 
    (@ID_CLIENTE, 'Max', 'Perro', 'Labrador', 'M', '2020-09-22', 25.5, 'Marrón');
    
    -- 13. Obtener ID_MASCOTA
    SELECT @ID_MASCOTA = SCOPE_IDENTITY();
    
    IF @ID_MASCOTA IS NULL
    BEGIN
        RAISERROR('No se pudo obtener el ID de la mascota', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- 14. Verificar que el servicio con ID 3 (VACUNA) existe
    IF NOT EXISTS (SELECT 1 FROM SERVICIO WHERE ID_SERVICIO = 3 AND NOMBRE_SERVICIO = 'VACUNA')
    BEGIN
        RAISERROR('El servicio de Vacunas no existe o no tiene el ID esperado', 16, 1);
        
        -- Mostrar servicios disponibles
        SELECT ID_SERVICIO, NOMBRE_SERVICIO FROM SERVICIO;
        
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- 15. Crear cita para vacunación
    INSERT INTO CITA (ID_CLIENTE, ID_SERVICIO, FECHA_HORA, OBSERVACIONES)
    VALUES (@ID_CLIENTE, 3, '2023-09-22T10:00:00', 'Vacunación anual');
    
    -- 16. Obtener ID_CITA
    SET @ID_CITA = SCOPE_IDENTITY();
    
    -- 17. Asociar mascota a cita
    INSERT INTO MASCOTA_CITA (ID_CITA, ID_MASCOTA)
    VALUES (@ID_CITA, @ID_MASCOTA);
    
    -- 18. Aplicar vacuna a mascota (Rabia)
    EXEC SP_REGISTRAR_VACUNA_APLICADA 
        @ID_MASCOTA = @ID_MASCOTA,
        @NOMBRE = 'Rabia',
        @DESCRIPCION = 'Protección contra el virus de la rabia',
        @PERIODO_MESES = 12,
        @FECHA_APLICACION = '2023-09-20'
    
    SET @ID_VACUNA = SCOPE_IDENTITY();
    
    -- Verificar que el veterinario con ID 10 (asignado a vacunación) existe
    IF NOT EXISTS (SELECT 1 FROM VETERINARIO WHERE ID_VETERINARIO = 10)
    BEGIN
        RAISERROR('El veterinario con ID 10 no existe', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
    
    -- 19. Insertar atención médica para la vacunación
    INSERT INTO ATENCION_MEDICA (ID_CITA, ID_MASCOTA, ID_VETERINARIO, DIAGNOSTICO, TRATAMIENTO, OBSERVACIONES)
    VALUES (@ID_CITA, @ID_MASCOTA, 10, 'Vacunación anual', 'Vacuna antirrábica aplicada', 'Mascota en buen estado');
    
    -- 20. Obtener ID_ATENCION
    SET @ID_ATENCION = SCOPE_IDENTITY();
    
    -- 21. Crear método de pago para la factura
    INSERT INTO METODO_PAGO (METODO, VALOR_TOTAL)
    VALUES ('EFECTIVO', 10.00); -- Precio del servicio de vacunación
    
    SET @ID_METODO_PAGO = SCOPE_IDENTITY();
    
    -- 22. Generar factura
    DECLARE @SUBTOTAL DECIMAL(10,2) = 10.00;
    DECLARE @IVA DECIMAL(10,2) = @SUBTOTAL * 0.12;
    DECLARE @TOTAL DECIMAL(10,2) = @SUBTOTAL + @IVA;
    
    INSERT INTO FACTURA (ID_CLIENTE, SUBTOTAL, IVA, TOTAL, ESTADO, ID_METODO_PAGO)
    VALUES (@ID_CLIENTE, @SUBTOTAL, @IVA, @TOTAL, 'PAGADA', @ID_METODO_PAGO);
    
    SET @ID_FACTURA = SCOPE_IDENTITY();
    
    -- 23. Detalle de factura para la vacunación
    INSERT INTO DETALLE_FACTURA (
        ID_FACTURA,
        ID_SERVICIO,
        CANTIDAD,
        PRECIO_UNITARIO,
        DESCUENTO,
        TOTAL,
        ID_ATENCION_MEDICA,
        ID_MASCOTA
    )
    VALUES (
        @ID_FACTURA,     -- ID de la factura generada
        3,               -- ID del servicio: Vacunas
        1,               -- Cantidad
        10.00,           -- Precio unitario
        0.00,            -- Descuento
        10.00,           -- Total (sin descuento)
        @ID_ATENCION,    -- ID de la atención médica registrada
        @ID_MASCOTA      -- ID de la mascota atendida
    );
    
    -- 24. Actualizar estado de la cita a COMPLETADA
    UPDATE CITA SET ESTADO = 'COMPLETADA' WHERE ID_CITA = @ID_CITA;
    
    COMMIT TRANSACTION;
    
    PRINT 'Proceso completado exitosamente';
    
    -- 25. Consultar citas completadas
    SELECT 
        C.ID_CITA,
        CONCAT(CL.NOMBRE, ' ', CL.APELLIDO) AS CLIENTE,
        M.NOMBRE AS MASCOTA,
        S.NOMBRE_SERVICIO,
        C.FECHA_HORA,
        C.ESTADO
    FROM CITA C
    JOIN CLIENTE CL ON C.ID_CLIENTE = CL.ID_CLIENTE
    JOIN MASCOTA_CITA MC ON C.ID_CITA = MC.ID_CITA
    JOIN MASCOTA M ON MC.ID_MASCOTA = M.ID_MASCOTA
    JOIN SERVICIO S ON C.ID_SERVICIO = S.ID_SERVICIO
    WHERE C.ESTADO = 'COMPLETADA';
    
    -- 26. Mostrar vacunas aplicadas
    SELECT 
        VA.ID_VACUNA,
        VA.NOMBRE,
        VA.DESCRIPCION,
        VA.FECHA_APLICACION,
        VA.FECHA_PROXIMA,
        M.NOMBRE AS MASCOTA,
        CONCAT(C.NOMBRE, ' ', C.APELLIDO) AS CLIENTE
    FROM VACUNA_APLICADA VA
    JOIN MASCOTA M ON VA.ID_MASCOTA = M.ID_MASCOTA
    JOIN CLIENTE C ON M.ID_CLIENTE = C.ID_CLIENTE;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    
    PRINT 'Error: ' + ERROR_MESSAGE();
    PRINT 'Error en la línea: ' + CAST(ERROR_LINE() AS VARCHAR);
    
    -- Mostrar información adicional para depuración
    PRINT 'Valores de variables al momento del error:';
    PRINT CONCAT('@ID_CLIENTE: ', ISNULL(CAST(@ID_CLIENTE AS VARCHAR), 'NULL'));
    PRINT CONCAT('@ID_MASCOTA: ', ISNULL(CAST(@ID_MASCOTA AS VARCHAR), 'NULL'));
    PRINT CONCAT('@ID_CITA: ', ISNULL(CAST(@ID_CITA AS VARCHAR), 'NULL'));
    PRINT CONCAT('@ID_ATENCION: ', ISNULL(CAST(@ID_ATENCION AS VARCHAR), 'NULL'));
    PRINT CONCAT('@ID_VACUNA: ', ISNULL(CAST(@ID_VACUNA AS VARCHAR), 'NULL'));
END CATCH;
GO
SELECT name AS Nombre_Procedimiento
FROM sys.objects
WHERE type = 'P'
ORDER BY name;
GO
SELECT COUNT(*) AS Total_Procedimientos
FROM sys.objects
WHERE type = 'P';
