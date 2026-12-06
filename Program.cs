using Npgsql;

// Cadena de conexión: usa la variable de entorno HOTEL_DB si existe.
string connString = Environment.GetEnvironmentVariable("HOTEL_DB")
    ?? "Host=localhost;Port=5432;Database=hotel_barraba_sada;Username=postgres;Password=Emil3000";

await using var dataSource = NpgsqlDataSource.Create(connString);
var repo = new HotelRepositorio(dataSource);

bool salir = false;
while (!salir)
{
    Console.WriteLine("==================================");
    Console.WriteLine("        HOTEL BARRABA SADA");
    Console.WriteLine("==================================");
    Console.WriteLine(" 1. Listar huéspedes");
    Console.WriteLine(" 2. Buscar huésped (nombre, apellido o ciudad)");
    Console.WriteLine(" 3. Ver reservas (JOIN)");
    Console.WriteLine(" 4. Estadística de ingresos por tipo de habitación");
    Console.WriteLine(" 5. Agregar huésped");
    Console.WriteLine(" 6. Actualizar teléfono y ciudad de un huésped");
    Console.WriteLine(" 7. Eliminar huésped");
    Console.WriteLine(" 0. Salir");
    Console.WriteLine("==================================");

    try
    {
        string opcion = Entrada.Opcion("Seleccione una opción: ");
        Console.WriteLine();

        switch (opcion)
        {
            case "1": await ListarHuespedes(); break;
            case "2": await BuscarHuesped(); break;
            case "3": await VerReservas(); break;
            case "4": await VerEstadistica(); break;
            case "5": await AgregarHuesped(); break;
            case "6": await ActualizarHuesped(); break;
            case "7": await EliminarHuesped(); break;
            case "0": salir = true; Console.WriteLine("¡Hasta luego!"); break;
            default: Console.WriteLine("Opción inválida. Elija un número del 0 al 7."); break;
        }
    }
    catch (EndOfStreamException)
    {
        // Se cerró la entrada del teclado: terminar sin error
        salir = true;
    }
    catch (PostgresException ex)
    {
        Console.WriteLine($"Error de base de datos: {MensajeAmigable(ex)}");
    }
    catch (NpgsqlException ex)
    {
        Console.WriteLine($"No se pudo comunicar con la base de datos: {ex.Message}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error inesperado: {ex.Message}");
    }

    if (!salir)
    {
        try { Entrada.Pausa(); }
        catch (EndOfStreamException) { salir = true; }
        Console.WriteLine();
    }
}

// ---------------- Opciones del menú ----------------

// 1. Listar
async Task ListarHuespedes()
{
    Console.WriteLine("--- Huéspedes ---");
    MostrarHuespedes(await repo.ListarHuespedesAsync());
}

// 2. Buscar
async Task BuscarHuesped()
{
    string texto = Entrada.Texto("Nombre, apellido o ciudad a buscar: ");
    var resultado = await repo.BuscarAsync(texto);

    Console.WriteLine();
    if (resultado.Count == 0)
        Console.WriteLine("No se encontraron huéspedes.");
    else
        MostrarHuespedes(resultado);
}

// 3. JOIN
async Task VerReservas()
{
    var reservas = await repo.ListarReservasAsync();
    if (reservas.Count == 0)
    {
        Console.WriteLine("No hay reservas registradas.");
        return;
    }

    Console.WriteLine($"{"Id",3} {"Huésped",-22} {"Hab.",4} {"Tipo",-19} {"Entrada",-10} {"Salida",-10} {"Noches",6} {"Total",10}  Estado");
    foreach (var r in reservas)
    {
        Console.WriteLine($"{r.Id,3} {r.Huesped,-22} {r.Habitacion,4} {r.Tipo,-19} " +
                          $"{r.Entrada:yyyy-MM-dd} {r.Salida:yyyy-MM-dd} {r.Noches,6} {r.Total,10:N2}  {r.Estado}");
    }
}

// 4. Estadística
async Task VerEstadistica()
{
    var datos = await repo.EstadisticaPorTipoAsync();
    if (datos.Count == 0)
    {
        Console.WriteLine("No hay reservas para calcular estadísticas.");
        return;
    }

    Console.WriteLine("Reservas no canceladas por tipo de habitación\n");
    Console.WriteLine($"{"Tipo",-20} {"Reservas",8} {"Ingresos",12} {"Prom. noches",13}");
    foreach (var e in datos)
        Console.WriteLine($"{e.Tipo,-20} {e.Reservas,8} {e.Ingresos,12:N2} {e.PromedioNoches,13:N1}");

    Console.WriteLine($"\nTotal ingresos: {datos.Sum(e => e.Ingresos):N2}");
}

// 5. INSERT
async Task AgregarHuesped()
{
    Console.WriteLine("--- Nuevo huésped ---");
    string nombre = Entrada.Texto("Nombre: ");
    string apellido = Entrada.Texto("Apellido: ");
    string cedula = Entrada.Texto("Cédula: ", 20);
    string email = Entrada.Email("Email: ");
    string telefono = Entrada.Texto("Teléfono: ", 20);
    string ciudad = Entrada.Texto("Ciudad: ");

    int id = await repo.AgregarAsync(nombre, apellido, cedula, email, telefono, ciudad);
    Console.WriteLine($"\nHuésped agregado con id {id}.");
}

// 6. UPDATE
async Task ActualizarHuesped()
{
    int id = Entrada.Entero("Id del huésped: ");
    var huesped = await repo.ObtenerAsync(id);
    if (huesped is null)
    {
        Console.WriteLine("No existe un huésped con ese id.");
        return;
    }

    Console.WriteLine($"Huésped: {huesped.Nombre} {huesped.Apellido} " +
                      $"(teléfono: {huesped.Telefono}, ciudad: {huesped.Ciudad ?? "sin ciudad"})");
    string telefono = Entrada.Texto("Nuevo teléfono: ", 20);
    string ciudad = Entrada.Texto("Nueva ciudad: ");

    bool ok = await repo.ActualizarContactoAsync(id, telefono, ciudad);
    Console.WriteLine(ok ? "\nHuésped actualizado." : "\nNo existe un huésped con ese id.");
}

// 7. DELETE con confirmación
async Task EliminarHuesped()
{
    int id = Entrada.Entero("Id del huésped a eliminar: ");
    var huesped = await repo.ObtenerAsync(id);
    if (huesped is null)
    {
        Console.WriteLine("No existe un huésped con ese id.");
        return;
    }

    if (!Entrada.Confirmar($"¿Eliminar a {huesped.Nombre} {huesped.Apellido}?"))
    {
        Console.WriteLine("Operación cancelada.");
        return;
    }

    bool ok = await repo.EliminarAsync(id);
    Console.WriteLine(ok ? "Huésped eliminado." : "No existe un huésped con ese id.");
}

// ---------------- Utilidades ----------------

void MostrarHuespedes(List<Huesped> lista)
{
    Console.WriteLine($"{"Id",3} {"Nombre",-22} {"Cédula",-14} {"Teléfono",-13} {"Ciudad",-14} Email");
    foreach (var h in lista)
    {
        Console.WriteLine($"{h.Id,3} {h.Nombre + " " + h.Apellido,-22} {h.Cedula,-14} " +
                          $"{h.Telefono,-13} {h.Ciudad ?? "(sin ciudad)",-14} {h.Email}");
    }
    Console.WriteLine($"\nTotal: {lista.Count}");
}

// Traduce los errores más comunes de PostgreSQL a un mensaje claro
string MensajeAmigable(PostgresException ex) => ex.SqlState switch
{
    PostgresErrorCodes.UniqueViolation     => "Ya existe un huésped con esa cédula o ese email.",
    PostgresErrorCodes.ForeignKeyViolation => "No se puede eliminar: el huésped tiene reservas asociadas.",
    PostgresErrorCodes.CheckViolation      => "Algún dato no cumple las reglas de la tabla.",
    PostgresErrorCodes.NotNullViolation    => "Falta un dato obligatorio.",
    PostgresErrorCodes.UndefinedTable      => "Falta una tabla. ¿Ejecutó el script hotel_barraba_sada.sql?",
    _ => ex.MessageText
};
