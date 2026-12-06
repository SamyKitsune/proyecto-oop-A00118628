# Hotel Barraba Sada

Proyecto de base de datos PostgreSQL y aplicación de consola en C# (.NET 10 + Npgsql).

## Contenido
- `hotel_barraba_sada.sql`: tablas, datos de prueba y consultas SELECT.
- `Program.cs`, `HotelRepositorio.cs`, `Entrada.cs`, `Modelos.cs`: aplicación de consola.
- `HotelBarrabaSada.csproj`: proyecto .NET.

## Cómo ejecutarlo
1. Crear la base: `CREATE DATABASE hotel_barraba_sada;`
2. Ejecutar `hotel_barraba_sada.sql` sobre esa base.
3. Configurar la cadena de conexión en `Program.cs` o en la variable de entorno `HOTEL_DB`.
4. Ejecutar `dotnet run`.
