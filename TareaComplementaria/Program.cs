using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using TareaComplementaria;

DatabaseConfig dbConfig = new DatabaseConfig();
PacienteRepository repository = new PacienteRepository(dbConfig);
bool activo = true;

try
{
    Console.WriteLine("Conectando con SQL Server...");
    dbConfig.AsegurarBaseDeDatos();
}
catch (SqlException ex)
{
    Console.WriteLine($"Error de conexión con SQL Server: {ex.Message}");
    return;
}

while (activo)
{
    try
    {
        Console.Clear();
        Console.WriteLine("=========================================================");
        Console.WriteLine("              SISTEMA DE REGISTRO DE PACIENTES           ");
        Console.WriteLine("=========================================================");
        Console.WriteLine(" 1. Registrar nuevo paciente");
        Console.WriteLine(" 2. Mostrar todos los pacientes");
        Console.WriteLine(" 3. Buscar paciente por cédula");
        Console.WriteLine(" 4. Actualizar paciente");
        Console.WriteLine(" 5. Eliminar paciente");
        Console.WriteLine(" 6. Salir");
        Console.WriteLine("---------------------------------------------------------");
        Console.Write(" Seleccione una opción (1-6): ");

        string? opcion = Console.ReadLine();

        switch (opcion)
        {
            case "1":
                CrearPaciente();
                break;
            case "2":
                ListarPacientes();
                break;
            case "3":
                BuscarPaciente();
                break;
            case "4":
                ActualizarPaciente();
                break;
            case "5":
                EliminarPaciente();
                break;
            case "6":
                Console.Write("\n ¿Desea salir del sistema? (S/N): ");
                if (Console.ReadLine()?.Trim().ToUpper() == "S")
                {
                    activo = false;
                    Console.WriteLine("\n Saliendo del sistema...");
                }
                break;
            default:
                Console.WriteLine("\n Opción inválida. Intente del 1 al 6.");
                Pausar();
                break;
        }
    }
    catch (FormatException)
    {
        Console.WriteLine("\n Error: Formato de dato inválido.");
        Pausar();
    }
    catch (OverflowException)
    {
        Console.WriteLine("\n Error: El valor numérico ingresado es demasiado grande.");
        Pausar();
    }
    catch (SqlException ex)
    {
        if (ex.Number == 2627 || ex.Number == 2601)
        {
            Console.WriteLine("\n Error: Ya existe un paciente registrado con esa cédula.");
        }
        else
        {
            Console.WriteLine($"\n Error de base de datos: {ex.Message}");
        }
        Pausar();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\n Error en la aplicación: {ex.Message}");
        Pausar();
    }
}

void CrearPaciente()
{
    Console.Clear();
    Console.WriteLine("--- REGISTRAR NUEVO PACIENTE ---");

    Console.Write(" Nombre: ");
    string nombre = LeerObligatorio();

    Console.Write(" Apellido: ");
    string apellido = LeerObligatorio();

    Console.Write(" Cédula (Ej. 402-1234567-8): ");
    string cedula = LeerObligatorio();

    Console.Write(" Fecha de Nacimiento (YYYY-MM-DD): ");
    DateTime fechaNacimiento = LeerFecha();

    Console.Write(" Teléfono: ");
    string telefono = Console.ReadLine()?.Trim() ?? "";

    Console.Write(" Tipo de Sangre: ");
    string tipoSangre = LeerObligatorio().ToUpper();

    Console.Write(" Diagnóstico: ");
    string diagnostico = Console.ReadLine()?.Trim() ?? "";

    Paciente nuevo = new Paciente(0, nombre, apellido, cedula, fechaNacimiento, telefono, tipoSangre, diagnostico, DateTime.Now);

    if (repository.Insertar(nuevo))
    {
        Console.WriteLine("\n Paciente registrado correctamente.");
    }
    else
    {
        Console.WriteLine("\n No se pudo registrar el paciente.");
    }
    Pausar();
}

void ListarPacientes()
{
    Console.Clear();
    Console.WriteLine("--- LISTADO DE PACIENTES ---");

    List<Paciente> lista = repository.ObtenerTodos();

    if (lista.Count == 0)
    {
        Console.WriteLine(" No hay pacientes registrados.");
    }
    else
    {
        foreach (Paciente p in lista)
        {
            Console.WriteLine($" [ID: {p.Id}] {p.NombreCompleto} | Cédula: {p.Cedula} | Sangre: {p.TipoSangre}");
            Console.WriteLine($" Nacimiento: {p.FechaNacimiento:dd/MM/yyyy} ({p.Edad} años) | Tel: {p.Telefono}");
            Console.WriteLine($" Diagnóstico: {p.Diagnostico}");
            Console.WriteLine(" -------------------------------------------------------------------------");
        }
    }
    Pausar();
}

void BuscarPaciente()
{
    Console.Clear();
    Console.WriteLine("--- BUSCAR PACIENTE POR CÉDULA ---");

    Console.Write(" Ingrese la cédula a buscar: ");
    string cedula = LeerObligatorio();

    Paciente? p = repository.ObtenerPorCedula(cedula);

    if (p != null)
    {
        Console.WriteLine($"\n ID: {p.Id}");
        Console.WriteLine($" Nombre: {p.NombreCompleto}");
        Console.WriteLine($" Cédula: {p.Cedula}");
        Console.WriteLine($" Fecha de Nacimiento: {p.FechaNacimiento:dd/MM/yyyy} ({p.Edad} años)");
        Console.WriteLine($" Teléfono: {p.Telefono}");
        Console.WriteLine($" Tipo de Sangre: {p.TipoSangre}");
        Console.WriteLine($" Diagnóstico: {p.Diagnostico}");
        Console.WriteLine($" Fecha de Registro: {p.FechaRegistro}");
    }
    else
    {
        Console.WriteLine("\n Paciente no encontrado.");
    }
    Pausar();
}

void ActualizarPaciente()
{
    Console.Clear();
    Console.WriteLine("--- ACTUALIZAR PACIENTE ---");

    Console.Write(" Ingrese la cédula del paciente: ");
    string cedula = LeerObligatorio();

    Paciente? p = repository.ObtenerPorCedula(cedula);

    if (p != null)
    {
        Console.WriteLine($"\n Modificando datos de: {p.NombreCompleto}");
        Console.Write($" Nuevo teléfono ({p.Telefono}): ");
        string nuevoTel = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(nuevoTel)) p.Telefono = nuevoTel;

        Console.Write($" Nuevo diagnóstico ({p.Diagnostico}): ");
        string nuevoDiag = Console.ReadLine()?.Trim() ?? "";
        if (!string.IsNullOrWhiteSpace(nuevoDiag)) p.Diagnostico = nuevoDiag;

        if (repository.Actualizar(p))
        {
            Console.WriteLine("\n Paciente actualizado correctamente.");
        }
        else
        {
            Console.WriteLine("\n No se pudieron actualizar los datos.");
        }
    }
    else
    {
        Console.WriteLine("\n Paciente no encontrado.");
    }
    Pausar();
}

void EliminarPaciente()
{
    Console.Clear();
    Console.WriteLine("--- ELIMINAR PACIENTE ---");

    Console.Write(" Ingrese la cédula del paciente a eliminar: ");
    string cedula = LeerObligatorio();

    Paciente? p = repository.ObtenerPorCedula(cedula);

    if (p != null)
    {
        Console.Write($"\n ¿Está seguro que desea eliminar a {p.NombreCompleto}? (S/N): ");
        if (Console.ReadLine()?.Trim().ToUpper() == "S")
        {
            if (repository.Eliminar(p.Id))
            {
                Console.WriteLine("\n Paciente eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("\n No se pudo eliminar el paciente.");
            }
        }
        else
        {
            Console.WriteLine("\n Operación cancelada.");
        }
    }
    else
    {
        Console.WriteLine("\n Paciente no encontrado.");
    }
    Pausar();
}

string LeerObligatorio()
{
    string? entrada = Console.ReadLine()?.Trim();
    while (string.IsNullOrWhiteSpace(entrada))
    {
        Console.Write(" Este campo es obligatorio. Ingrese valor: ");
        entrada = Console.ReadLine()?.Trim();
    }
    return entrada;
}

DateTime LeerFecha()
{
    while (true)
    {
        string? entrada = Console.ReadLine();
        if (DateTime.TryParse(entrada, out DateTime fecha))
        {
            return fecha;
        }
        Console.Write(" Formato inválido (use YYYY-MM-DD): ");
    }
}

void Pausar()
{
    Console.WriteLine("\n Presione cualquier tecla para continuar...");
    Console.ReadKey();
}
