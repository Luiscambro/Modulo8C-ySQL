namespace Biblioteca.Models;

// Estados permitidos para controlar si un libro puede prestarse o devolverse.
public enum EstadoLibro
{
    Disponible,
    Prestado
}

public class Libro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Autor { get; set; } = string.Empty;

    // El estado solo puede cambiar mediante las reglas de Prestar y Devolver.
    public EstadoLibro Estado { get; private set; } = EstadoLibro.Disponible;

    // Cambia el libro a prestado únicamente si estaba disponible.
    public bool Prestar()
    {
        // Evita prestar dos veces el mismo libro.
        if (Estado == EstadoLibro.Prestado)
        {
            return false;
        }

        Estado = EstadoLibro.Prestado;
        return true;
    }

    // Cambia el libro a disponible únicamente si estaba prestado.
    public bool Devolver()
    {
        // Evita devolver un libro que ya está disponible.
        if (Estado == EstadoLibro.Disponible)
        {
            return false;
        }

        Estado = EstadoLibro.Disponible;
        return true;
    }
}
