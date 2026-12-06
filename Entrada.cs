// Lectura y validación de datos escritos por el usuario.
public static class Entrada
{
    // Lee una línea; si la entrada se cierra (Ctrl+Z / Ctrl+D) termina el programa limpiamente.
    private static string LeerLinea()
    {
        string? linea = Console.ReadLine();
        if (linea is null) throw new EndOfStreamException();
        return linea.Trim();
    }

    // Texto obligatorio, con largo máximo
    public static string Texto(string mensaje, int maxLargo = 50)
    {
        while (true)
        {
            Console.Write(mensaje);
            string valor = LeerLinea();

            if (valor.Length == 0)
                Console.WriteLine("El valor no puede estar vacío.");
            else if (valor.Length > maxLargo)
                Console.WriteLine($"Máximo {maxLargo} caracteres.");
            else
                return valor;
        }
    }

    // Correo con formato básico
    public static string Email(string mensaje)
    {
        while (true)
        {
            string valor = Texto(mensaje, 100);
            int arroba = valor.IndexOf('@');
            if (arroba > 0 && arroba < valor.Length - 1 && !valor.Contains(' '))
                return valor;
            Console.WriteLine("Correo inválido (ejemplo: nombre@dominio.com).");
        }
    }

    // Entero positivo
    public static int Entero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(LeerLinea(), out int numero) && numero > 0)
                return numero;
            Console.WriteLine("Debe ser un número entero mayor que 0.");
        }
    }

    // Respuesta s/n
    public static bool Confirmar(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje + " (s/n): ");
            string r = LeerLinea().ToLowerInvariant();
            if (r is "s" or "si" or "sí") return true;
            if (r is "n" or "no") return false;
            Console.WriteLine("Responda s o n.");
        }
    }

    // Menú: espera Enter para continuar
    public static void Pausa()
    {
        Console.Write("\nPresione Enter para continuar...");
        LeerLinea();
    }

    // Opción del menú (texto crudo, se valida en el switch)
    public static string Opcion(string mensaje)
    {
        Console.Write(mensaje);
        return LeerLinea();
    }
}
