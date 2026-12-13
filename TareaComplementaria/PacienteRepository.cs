using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace TareaComplementaria;

public class PacienteRepository
{
    private readonly DatabaseConfig _dbConfig;

    public PacienteRepository(DatabaseConfig dbConfig)
    {
        _dbConfig = dbConfig;
    }

    public bool Insertar(Paciente p)
    {
        const string query = @"
            INSERT INTO Pacientes (Nombre, Apellido, Cedula, FechaNacimiento, Telefono, TipoSangre, Diagnostico)
            VALUES (@Nombre, @Apellido, @Cedula, @FechaNacimiento, @Telefono, @TipoSangre, @Diagnostico);";

        using SqlConnection conn = _dbConfig.ObtenerConexion();
        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Nombre", p.Nombre);
        cmd.Parameters.AddWithValue("@Apellido", p.Apellido);
        cmd.Parameters.AddWithValue("@Cedula", p.Cedula);
        cmd.Parameters.AddWithValue("@FechaNacimiento", p.FechaNacimiento);
        cmd.Parameters.AddWithValue("@Telefono", p.Telefono);
        cmd.Parameters.AddWithValue("@TipoSangre", p.TipoSangre);
        cmd.Parameters.AddWithValue("@Diagnostico", p.Diagnostico);

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public List<Paciente> ObtenerTodos()
    {
        List<Paciente> lista = new();
        const string query = "SELECT Id, Nombre, Apellido, Cedula, FechaNacimiento, Telefono, TipoSangre, Diagnostico, FechaRegistro FROM Pacientes ORDER BY Nombre;";

        using SqlConnection conn = _dbConfig.ObtenerConexion();
        using SqlCommand cmd = new SqlCommand(query, conn);
        conn.Open();

        using SqlDataReader reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            lista.Add(MapearPaciente(reader));
        }

        return lista;
    }

    public Paciente? ObtenerPorCedula(string cedula)
    {
        const string query = "SELECT Id, Nombre, Apellido, Cedula, FechaNacimiento, Telefono, TipoSangre, Diagnostico, FechaRegistro FROM Pacientes WHERE Cedula = @Cedula;";

        using SqlConnection conn = _dbConfig.ObtenerConexion();
        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Cedula", cedula);

        conn.Open();
        using SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return MapearPaciente(reader);
        }

        return null;
    }

    public bool Actualizar(Paciente p)
    {
        const string query = "UPDATE Pacientes SET Telefono = @Telefono, Diagnostico = @Diagnostico WHERE Id = @Id;";

        using SqlConnection conn = _dbConfig.ObtenerConexion();
        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Telefono", p.Telefono);
        cmd.Parameters.AddWithValue("@Diagnostico", p.Diagnostico);
        cmd.Parameters.AddWithValue("@Id", p.Id);

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(int id)
    {
        const string query = "DELETE FROM Pacientes WHERE Id = @Id;";

        using SqlConnection conn = _dbConfig.ObtenerConexion();
        using SqlCommand cmd = new SqlCommand(query, conn);
        cmd.Parameters.AddWithValue("@Id", id);

        conn.Open();
        return cmd.ExecuteNonQuery() > 0;
    }

    private Paciente MapearPaciente(SqlDataReader reader)
    {
        return new Paciente(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetDateTime(4),
            reader.IsDBNull(5) ? "" : reader.GetString(5),
            reader.GetString(6),
            reader.IsDBNull(7) ? "" : reader.GetString(7),
            reader.GetDateTime(8)
        );
    }
}
