using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class LibrosController : Controller
{
    // Lista en memoria: los estados se reinician al detener la aplicación.
    private static readonly List<Libro> Libros =
    [
        new Libro { Id = 1, Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez" },
        new Libro { Id = 2, Titulo = "El principito", Autor = "Antoine de Saint-Exupéry" },
        new Libro { Id = 3, Titulo = "Orgullo y prejuicio", Autor = "Jane Austen" }
    ];

    public IActionResult Index()
    {
        // Envía la lista actual a la vista para mostrar libros y estados.
        return View(Libros);
    }

    // Recibe la solicitud del formulario para prestar un libro.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Prestar(int id)
    {
        // Busca el libro por el identificador enviado desde la vista.
        var libro = Libros.FirstOrDefault(libro => libro.Id == id);

        if (libro is null)
        {
            TempData["Mensaje"] = "No se encontró el libro seleccionado.";
            return RedirectToAction(nameof(Index));
        }

        // El modelo aplica la regla y devuelve si la operación fue posible.
        TempData["Mensaje"] = libro.Prestar()
            ? $"El libro \"{libro.Titulo}\" fue prestado correctamente."
            : $"No se puede prestar \"{libro.Titulo}\" porque ya está prestado.";

        return RedirectToAction(nameof(Index));
    }

    // Recibe la solicitud del formulario para devolver un libro.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Devolver(int id)
    {
        // Busca el libro por el identificador enviado desde la vista.
        var libro = Libros.FirstOrDefault(libro => libro.Id == id);

        if (libro is null)
        {
            TempData["Mensaje"] = "No se encontró el libro seleccionado.";
            return RedirectToAction(nameof(Index));
        }

        // El modelo impide devolver un libro que ya estaba disponible.
        TempData["Mensaje"] = libro.Devolver()
            ? $"El libro \"{libro.Titulo}\" fue devuelto correctamente."
            : $"No se puede devolver \"{libro.Titulo}\" porque ya está disponible.";

        return RedirectToAction(nameof(Index));
    }
}
