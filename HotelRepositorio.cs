using Npgsql;

// Acceso a datos del hotel. Todas las consultas usan parámetros (@nombre).
// Cada operación abre su propia conexión, así un fallo no afecta a las siguientes.
public class HotelRepositorio
{
    private readonly NpgsqlDataSource _db;

    public HotelRepositorio(NpgsqlDataSource db) => _db = db;

    private const string ColumnasHuesped =
        "id, nombre, apellido, cedula, email, telefono, ciudad";

    private static Huesped LeerHuesped(NpgsqlDataReader r) => new(
        r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3),
        r.GetString(4), r.GetString(5), r.IsDBNull(6) ? null : r.GetString(6));

    // 1. Listar huéspedes
    public async Task<List<Huesped>> ListarHuespedesAsync()
    {
        await using var cmd = _db.CreateCommand(
            $"SELECT {ColumnasHuesped} FROM huespedes ORDER BY id");
        await using var reader = await cmd.ExecuteReaderAsync();

        var lista = new List<Huesped>();
        while (await reader.ReadAsync()) lista.Add(LeerHuesped(reader));
        return lista;
    }

    // 2. Buscar por nombre, apellido o ciudad (parcial, sin distinguir mayúsculas)
    public async Task<List<Huesped>> BuscarAsync(string texto)
    {
        await using var cmd = _db.CreateCommand($"""
            SELECT {ColumnasHuesped}
            FROM huespedes
            WHERE nombre ILIKE @t OR apellido ILIKE @t OR ciudad ILIKE @t
            ORDER BY apellido, nombre
            """);
        cmd.Parameters.AddWithValue("t", $"%{texto}%");
        await using var reader = await cmd.ExecuteReaderAsync();

        var lista = new List<Huesped>();
        while (await reader.ReadAsync()) lista.Add(LeerHuesped(reader));
        return lista;
    }

    // Busca un huésped por id (null si no existe)
    public async Task<Huesped?> ObtenerAsync(int id)
    {
        await using var cmd = _db.CreateCommand(
            $"SELECT {ColumnasHuesped} FROM huespedes WHERE id = @id");
        cmd.Parameters.AddWithValue("id", id);
        await using var reader = await cmd.ExecuteReaderAsync();
        return await reader.ReadAsync() ? LeerHuesped(reader) : null;
    }

    // 3. JOIN: reservas con huésped, habitación y tipo
    public async Task<List<ReservaDetalle>> ListarReservasAsync()
    {
        await using var cmd = _db.CreateCommand("""
            SELECT r.id,
                   hu.nombre || ' ' || hu.apellido AS huesped,
                   h.numero,
                   t.nombre AS tipo,
                   r.fecha_entrada,
                   r.fecha_salida,
                   r.fecha_salida - r.fecha_entrada AS noches,
                   (r.fecha_salida - r.fecha_entrada) * t.precio_noche AS total,
                   r.estado
            FROM reservas r
            INNER JOIN huespedes hu       ON hu.id = r.huesped_id
            INNER JOIN habitaciones h     ON h.id  = r.habitacion_id
            INNER JOIN tipos_habitacion t ON t.id  = h.tipo_id
            ORDER BY r.fecha_entrada
            """);
        await using var reader = await cmd.ExecuteReaderAsync();

        var lista = new List<ReservaDetalle>();
        while (await reader.ReadAsync())
        {
            lista.Add(new ReservaDetalle(
                reader.GetInt32(0), reader.GetString(1), reader.GetInt32(2),
                reader.GetString(3), reader.GetFieldValue<DateOnly>(4),
                reader.GetFieldValue<DateOnly>(5), reader.GetInt32(6),
                reader.GetDecimal(7), reader.GetString(8)));
        }
        return lista;
    }

    // 4. Estadística: COUNT, SUM y AVG agrupados por tipo de habitación (sin canceladas)
    public async Task<List<EstadisticaTipo>> EstadisticaPorTipoAsync()
    {
        await using var cmd = _db.CreateCommand("""
            SELECT t.nombre,
                   COUNT(r.id) AS reservas,
                   SUM((r.fecha_salida - r.fecha_entrada) * t.precio_noche) AS ingresos,
                   ROUND(AVG(r.fecha_salida - r.fecha_entrada), 1) AS promedio_noches
            FROM tipos_habitacion t
            INNER JOIN habitaciones h ON h.tipo_id = t.id
            INNER JOIN reservas r     ON r.habitacion_id = h.id
            WHERE r.estado <> 'Cancelada'
            GROUP BY t.nombre
            ORDER BY ingresos DESC
            """);
        await using var reader = await cmd.ExecuteReaderAsync();

        var lista = new List<EstadisticaTipo>();
        while (await reader.ReadAsync())
        {
            lista.Add(new EstadisticaTipo(
                reader.GetString(0), reader.GetInt64(1),
                reader.GetDecimal(2), reader.GetDecimal(3)));
        }
        return lista;
    }

    // 5. INSERT: devuelve el id generado
    public async Task<int> AgregarAsync(string nombre, string apellido, string cedula,
                                        string email, string telefono, string? ciudad)
    {
        await using var cmd = _db.CreateCommand("""
            INSERT INTO huespedes (nombre, apellido, cedula, email, telefono, ciudad)
            VALUES (@nombre, @apellido, @cedula, @email, @telefono, @ciudad)
            RETURNING id
            """);
        cmd.Parameters.AddWithValue("nombre", nombre);
        cmd.Parameters.AddWithValue("apellido", apellido);
        cmd.Parameters.AddWithValue("cedula", cedula);
        cmd.Parameters.AddWithValue("email", email);
        cmd.Parameters.AddWithValue("telefono", telefono);
        cmd.Parameters.AddWithValue("ciudad", (object?)ciudad ?? DBNull.Value);

        return Convert.ToInt32(await cmd.ExecuteScalarAsync());
    }

    // 6. UPDATE: cambia teléfono y ciudad; true si el huésped existía
    public async Task<bool> ActualizarContactoAsync(int id, string telefono, string ciudad)
    {
        await using var cmd = _db.CreateCommand(
            "UPDATE huespedes SET telefono = @telefono, ciudad = @ciudad WHERE id = @id");
        cmd.Parameters.AddWithValue("telefono", telefono);
        cmd.Parameters.AddWithValue("ciudad", ciudad);
        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // 7. DELETE: true si el huésped existía
    public async Task<bool> EliminarAsync(int id)
    {
        await using var cmd = _db.CreateCommand("DELETE FROM huespedes WHERE id = @id");
        cmd.Parameters.AddWithValue("id", id);

        return await cmd.ExecuteNonQueryAsync() > 0;
    }
}
