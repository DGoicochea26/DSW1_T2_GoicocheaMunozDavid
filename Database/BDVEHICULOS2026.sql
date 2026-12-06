USE master;
GO

IF DB_ID('BDVEHICULOS2026') IS NULL
BEGIN
    CREATE DATABASE BDVEHICULOS2026;
END
GO

USE BDVEHICULOS2026;
GO

IF OBJECT_ID('dbo.Vehiculos', 'U') IS NULL
BEGIN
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
END
GO

CREATE OR ALTER PROCEDURE usp_ListarVehiculos
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM Vehiculos
    ORDER BY Id;
END
GO

CREATE OR ALTER PROCEDURE usp_ObtenerVehiculo
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM Vehiculos
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE usp_BuscarVehiculos
    @Marca VARCHAR(60) = NULL,
    @Modelo VARCHAR(60) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Placa, Marca, Modelo, Anio, Precio, Estado
    FROM Vehiculos
    WHERE (@Marca IS NULL OR Marca LIKE '%' + @Marca + '%')
      AND (@Modelo IS NULL OR Modelo LIKE '%' + @Modelo + '%')
    ORDER BY Marca, Modelo, Placa;
END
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

    INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES (@Placa, @Marca, @Modelo, @Anio, @Precio, @Estado);

    SELECT CAST(SCOPE_IDENTITY() AS INT);
END
GO

-- Los procedimientos de modificacion no usan SET NOCOUNT ON: el repositorio
-- necesita el numero de filas afectadas que devuelve ExecuteNonQuery.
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
    UPDATE Vehiculos
    SET Placa = @Placa,
        Marca = @Marca,
        Modelo = @Modelo,
        Anio = @Anio,
        Precio = @Precio,
        Estado = @Estado
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE usp_EliminarVehiculo
    @Id INT
AS
BEGIN
    DELETE FROM Vehiculos
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE usp_ReservarVehiculo
    @Id INT
AS
BEGIN
    UPDATE Vehiculos
    SET Estado = 'Reservado'
    WHERE Id = @Id
      AND Estado = 'Disponible';
END
GO

CREATE OR ALTER PROCEDURE usp_FinalizarReservaVehiculo
    @Id INT
AS
BEGIN
    UPDATE Vehiculos
    SET Estado = 'Disponible'
    WHERE Id = @Id
      AND Estado = 'Reservado';
END
GO

IF NOT EXISTS (SELECT 1 FROM Vehiculos)
BEGIN
    INSERT INTO Vehiculos (Placa, Marca, Modelo, Anio, Precio, Estado)
    VALUES
        ('ABC-123', 'Toyota',    'Corolla',  2022, 18500.00, 'Disponible'),
        ('DEF-456', 'Toyota',    'Hilux',    2023, 32000.00, 'Disponible'),
        ('GHI-789', 'Nissan',    'Sentra',   2021, 15900.00, 'Reservado'),
        ('JKL-012', 'Hyundai',   'Tucson',   2024, 27800.00, 'Mantenimiento'),
        ('MNO-345', 'Kia',       'Sportage', 2023, 26500.00, 'Disponible'),
        ('PQR-678', 'Chevrolet', 'Onix',     2022, 12400.00, 'Disponible');
END
GO
