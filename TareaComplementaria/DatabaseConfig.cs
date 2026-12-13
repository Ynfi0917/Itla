using System;
using Microsoft.Data.SqlClient;

namespace TareaComplementaria;

public class DatabaseConfig
{
    private const string ServerName = "localhost";
    private const string DatabaseName = "SistemaPacientesDB";

    public string MasterConnectionString =>
        $"Server={ServerName};Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

    public string ConnectionString =>
        $"Server={ServerName};Database={DatabaseName};Trusted_Connection=True;TrustServerCertificate=True;";

    public SqlConnection ObtenerConexion()
    {
        return new SqlConnection(ConnectionString);
    }

    public void AsegurarBaseDeDatos()
    {
        using (SqlConnection masterConn = new SqlConnection(MasterConnectionString))
        {
            masterConn.Open();
            string crearDbSql = $"IF DB_ID('{DatabaseName}') IS NULL CREATE DATABASE {DatabaseName};";
            using SqlCommand cmdDb = new SqlCommand(crearDbSql, masterConn);
            cmdDb.ExecuteNonQuery();
        }

        using (SqlConnection dbConn = ObtenerConexion())
        {
            dbConn.Open();
            string crearTablaSql = @"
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
                END";
            using SqlCommand cmdTabla = new SqlCommand(crearTablaSql, dbConn);
            cmdTabla.ExecuteNonQuery();

            string contarSql = "SELECT COUNT(*) FROM Pacientes;";
            using SqlCommand cmdContar = new SqlCommand(contarSql, dbConn);
            int total = Convert.ToInt32(cmdContar.ExecuteScalar());

            if (total == 0)
            {
                string seedSql = @"
                    INSERT INTO Pacientes (Nombre, Apellido, Cedula, FechaNacimiento, Telefono, TipoSangre, Diagnostico)
                    VALUES
                        ('Juan', 'Perez', '402-1234567-8', '1990-05-15', '809-555-0192', 'O+', 'Hipertensión controlada'),
                        ('Maria', 'Gomez', '001-9876543-2', '1985-11-22', '829-555-0143', 'A-', 'Chequeo general preventivo');";
                using SqlCommand cmdSeed = new SqlCommand(seedSql, dbConn);
                cmdSeed.ExecuteNonQuery();
            }
        }
    }
}
