CREATE DATABASE BDVEHICULOS2026;
GO

USE BDVEHICULOS2026;
GO

CREATE TABLE Vehiculos
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Placa VARCHAR(10) NOT NULL,
    Marca VARCHAR(60) NOT NULL,
    Modelo VARCHAR(60) NOT NULL,
    Anio INT NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Estado VARCHAR(20) NOT NULL
);
GO

CREATE OR ALTER PROCEDURE usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    FROM dbo.Vehiculos
    ORDER BY Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE usp_RegistrarVehiculo
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.Vehiculos
    (
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    )
    VALUES
    (
        @Placa,
        @Marca,
        @Modelo,
        @Anio,
        @Precio,
        @Estado
    );

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS Id;
END;
GO

CREATE OR ALTER PROCEDURE usp_ActualizarVehiculo
    @Id INT,
    @Placa VARCHAR(10),
    @Marca VARCHAR(60),
    @Modelo VARCHAR(60),
    @Anio INT,
    @Precio DECIMAL(10,2),
    @Estado VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET
        Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;

    SELECT CAST(@@ROWCOUNT AS INT) AS FilasAfectadas;
END;
GO

CREATE OR ALTER PROCEDURE usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.Vehiculos
    WHERE Id = @Id;

    SELECT CAST(@@ROWCOUNT AS INT) AS FilasAfectadas;
END;
GO

CREATE OR ALTER PROCEDURE usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
      AND Estado = 'Disponible';

    SELECT CAST(@@ROWCOUNT AS INT) AS FilasAfectadas;
END;
GO

CREATE OR ALTER PROCEDURE usp_FinalizarReserva
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
      AND Estado = 'Reservado';

    SELECT CAST(@@ROWCOUNT AS INT) AS FilasAfectadas;
END;
GO

CREATE OR ALTER PROCEDURE usp_BuscarVehiculos
    @Criterio VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Placa,
        Marca,
        Modelo,
        Anio,
        Precio,
        Estado
    FROM dbo.Vehiculos
    WHERE Marca LIKE '%' + @Criterio + '%'
       OR Modelo LIKE '%' + @Criterio + '%'
    ORDER BY Id DESC;
END;
GO

SELECT
    name AS NombreProcedimiento
FROM sys.procedures
WHERE name IN
(
    'usp_ListarVehiculos',
    'usp_RegistrarVehiculo',
    'usp_ActualizarVehiculo',
    'usp_EliminarVehiculo',
    'usp_ReservarVehiculo',
    'usp_FinalizarReserva',
    'usp_BuscarVehiculos'
)
ORDER BY name;
GO
