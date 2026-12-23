using LibrosApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace LibrosApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrosController : ControllerBase
{
    // Serializa los cambios para que dos préstamos simultáneos no se confirmen.
    private static readonly object Candado = new();
    private static readonly List<Libro> Libros =
    [
        new Libro { Id = 1, Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry", Disponible = true },
        new Libro { Id = 2, Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", Disponible = true },
        new Libro { Id = 3, Titulo = "Don Quijote de la Mancha", Autor = "Miguel de Cervantes", Disponible = true },
        new Libro { Id = 4, Titulo = "Harry Potter y la piedra filosofal", Autor = "J. K. Rowling", Disponible = true },
        new Libro { Id = 5, Titulo = "La isla del tesoro", Autor = "Robert Louis Stevenson", Disponible = true }
    ];

    [HttpGet]
    public ActionResult<IReadOnlyList<Libro>> ObtenerLibros()
    {
        lock (Candado)
        {
            return Ok(Libros.Select(Copiar).ToList());
        }
    }

    [HttpPost("{id:int}/prestar")]
    public ActionResult<Libro> Prestar(int id)
    {
        lock (Candado)
        {
            var libro = Libros.FirstOrDefault(libro => libro.Id == id);

            if (libro is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Libro no encontrado",
                    Detail = $"No existe un libro con el identificador {id}.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if (!libro.Disponible)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Libro no disponible",
                    Detail = $"\"{libro.Titulo}\" ya está prestado.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            libro.Disponible = false;
            return Ok(Copiar(libro));
        }
    }

    [HttpPost("{id:int}/devolver")]
    public ActionResult<Libro> Devolver(int id)
    {
        lock (Candado)
        {
            var libro = Libros.FirstOrDefault(libro => libro.Id == id);

            if (libro is null)
            {
                return NotFound(new ProblemDetails
                {
                    Title = "Libro no encontrado",
                    Detail = $"No existe un libro con el identificador {id}.",
                    Status = StatusCodes.Status404NotFound
                });
            }

            if (libro.Disponible)
            {
                return Conflict(new ProblemDetails
                {
                    Title = "Libro ya disponible",
                    Detail = $"\"{libro.Titulo}\" no tiene un préstamo activo.",
                    Status = StatusCodes.Status409Conflict
                });
            }

            libro.Disponible = true;
            return Ok(Copiar(libro));
        }
    }

    private static Libro Copiar(Libro libro)
    {
        return new Libro
        {
            Id = libro.Id,
            Titulo = libro.Titulo,
            Autor = libro.Autor,
            Disponible = libro.Disponible
        };
    }
}
