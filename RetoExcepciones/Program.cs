using RetoExcepciones;

Console.WriteLine("=== Reto de excepciones: validación de edad ===");
Console.Write("Ingresa una edad entera entre 0 y 120: ");

try
{
    string? entrada = Console.ReadLine();

    if (!int.TryParse(entrada, out int edad))
    {
        throw new FormatException("La entrada debe ser un número entero.");
    }

    if (edad < 0 || edad > 120)
    {
        throw new EdadInvalidaException($"La edad {edad} no es válida. Debe estar entre 0 y 120.");
    }

    Console.WriteLine($"Edad válida: {edad} años.");
}
catch (FormatException ex)
{
    Console.WriteLine($"Error de formato: {ex.Message}");
}
catch (EdadInvalidaException ex)
{
    Console.WriteLine($"Edad inválida: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Ocurrió un error inesperado: {ex.Message}");
}
finally
{
    Console.WriteLine("Validación finalizada. Cerrando el proceso.");
}
