namespace Biblioteca.Models;

// DTO que MVC utiliza para leer la representación del libro enviada por la API.
public class Libro
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Autor { get; set; } = string.Empty;

    public bool Disponible { get; set; }
}
