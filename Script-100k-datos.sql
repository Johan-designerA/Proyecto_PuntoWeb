--INSERCION DE 100K DE CLIENTES
USE [NorthWindDB];
GO

SET NOCOUNT ON;

DECLARE @RowsToInsert INT = 100000;
DECLARE @Inserted INT = 0;

PRINT 'Iniciando inserción...';

WHILE @Inserted < @RowsToInsert
BEGIN
    ;WITH N AS
    (
        SELECT TOP (5000)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a
        CROSS JOIN sys.all_objects b
    ),
    RandomIds AS
    (
        SELECT DISTINCT
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) AS NuevoId
        FROM N
    )
    INSERT INTO dbo.Customers
    (
        Id,
        Name,
        LastName,
        CurrentBalance,
        Estado
    )
    SELECT TOP (@RowsToInsert - @Inserted)
        R.NuevoId,
        'NOMBRE_' + R.NuevoId,
        'APELLIDO_' + R.NuevoId,
        0.00,
        1
    FROM RandomIds R
    WHERE NOT EXISTS
    (
        SELECT 1
        FROM dbo.Customers C
        WHERE C.Id = R.NuevoId
    );

    SET @Inserted = @Inserted + @@ROWCOUNT;

    PRINT CONCAT('Insertados: ', @Inserted);
END

PRINT 'Proceso finalizado.';
GO

-- CONTEO DE CLIENTES
SELECT COUNT(*) FROM [dbo].[Customers];




-- INSERCION DE 100K DE PRODUCTOS
USE [NorthWindDB];
GO

SET NOCOUNT ON;

DECLARE @RowsToInsert INT = 100000;
DECLARE @Inserted INT = 0;

PRINT 'Iniciando inserción de productos...';

WHILE @Inserted < @RowsToInsert
BEGIN
    ;WITH N AS
    (
        SELECT TOP (5000)
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS n
        FROM sys.all_objects a
        CROSS JOIN sys.all_objects b
    )
    INSERT INTO dbo.Products
    (
        Name,
        UnitsInStock,
        UnitPrice,
        Estado,
        Iva,
        Imagen
    )
    SELECT

        -- Nombre en MAYUSCULAS
        'PRODUCTO_' +
        UPPER(
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26) +
            CHAR(65 + ABS(CHECKSUM(NEWID())) % 26)
        ),

        -- Stock aleatorio
        ABS(CHECKSUM(NEWID())) % 500,

        -- Precio aleatorio
        CAST((ABS(CHECKSUM(NEWID())) % 50000) / 100.0 + 1 AS DECIMAL(10,2)),

        -- Estado 0 o 1
        ABS(CHECKSUM(NEWID())) % 2,

        -- IVA fijo
        0.15,

        -- Imagen NULL
        NULL

    FROM N;

    SET @Inserted = @Inserted + @@ROWCOUNT;

    PRINT CONCAT('Insertados: ', @Inserted);
END

PRINT 'Proceso finalizado.';
GO

-- CONTEO DE PRODUCTOS
SELECT COUNT(*) FROM [dbo].[Products];