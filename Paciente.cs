using System;

namespace TareaComplementaria;

public class Paciente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Cedula { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string Telefono { get; set; } = string.Empty;
    public string TipoSangre { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }

    public string NombreCompleto => $"{Nombre} {Apellido}".Trim();

    public int Edad
    {
        get
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;
            if (FechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            return edad;
        }
    }

    public Paciente()
    {
    }

    public Paciente(int id, string nombre, string apellido, string cedula, DateTime fechaNacimiento, string telefono, string tipoSangre, string diagnostico, DateTime fechaRegistro)
    {
        Id = id;
        Nombre = nombre;
        Apellido = apellido;
        Cedula = cedula;
        FechaNacimiento = fechaNacimiento;
        Telefono = telefono;
        TipoSangre = tipoSangre;
        Diagnostico = diagnostico;
        FechaRegistro = fechaRegistro;
    }
}
