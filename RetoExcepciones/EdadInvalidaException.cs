namespace RetoExcepciones;

/// <summary>Excepción que indica que la edad no está en el rango permitido.</summary>
public class EdadInvalidaException : Exception
{
    public EdadInvalidaException()
        : base("La edad debe estar entre 0 y 120 años.")
    {
    }

    public EdadInvalidaException(string message)
        : base(message)
    {
    }
}
