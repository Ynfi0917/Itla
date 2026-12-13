IF DB_ID('SistemaPacientesDB') IS NULL
BEGIN
    CREATE DATABASE SistemaPacientesDB;
END
GO

USE SistemaPacientesDB;
GO

IF OBJECT_ID('dbo.Pacientes', 'U') IS NULL
BEGIN
    CREATE TABLE Pacientes (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Nombre VARCHAR(100) NOT NULL,
        Apellido VARCHAR(100) NOT NULL,
        Cedula VARCHAR(20) UNIQUE NOT NULL,
        FechaNacimiento DATE NOT NULL,
        Telefono VARCHAR(20) NULL,
        TipoSangre VARCHAR(5) NOT NULL,
        Diagnostico VARCHAR(MAX) NULL,
        FechaRegistro DATETIME DEFAULT GETDATE() NOT NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Pacientes)
BEGIN
    INSERT INTO Pacientes (Nombre, Apellido, Cedula, FechaNacimiento, Telefono, TipoSangre, Diagnostico)
    VALUES
        ('Juan', 'Perez', '402-1234567-8', '1990-05-15', '809-555-0192', 'O+', 'Hipertensión controlada'),
        ('Maria', 'Gomez', '001-9876543-2', '1985-11-22', '829-555-0143', 'A-', 'Chequeo general preventivo');
END
GO
