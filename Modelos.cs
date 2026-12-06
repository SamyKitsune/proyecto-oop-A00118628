// Modelos de datos que devuelve el repositorio.

public record Huesped(
    int Id,
    string Nombre,
    string Apellido,
    string Cedula,
    string Email,
    string Telefono,
    string? Ciudad);

public record ReservaDetalle(
    int Id,
    string Huesped,
    int Habitacion,
    string Tipo,
    DateOnly Entrada,
    DateOnly Salida,
    int Noches,
    decimal Total,
    string Estado);

public record EstadisticaTipo(
    string Tipo,
    long Reservas,
    decimal Ingresos,
    decimal PromedioNoches);
