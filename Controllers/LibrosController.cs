using Biblioteca.Models;
using Biblioteca.Services;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class LibrosController(LibrosApiService librosApi) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var resultado = await librosApi.ObtenerLibrosAsync(cancellationToken);
        ViewData["ErrorApi"] = resultado.Mensaje;
        return View(resultado.Datos ?? []);
    }

    // MVC muestra éxito únicamente cuando la API confirma la operación.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Prestar(int id, CancellationToken cancellationToken)
    {
        var resultado = await librosApi.PrestarAsync(id, cancellationToken);
        TempData["TipoMensaje"] = resultado.Exitoso ? "success" : "danger";
        TempData["Mensaje"] = resultado.Exitoso
            ? $"El libro \"{resultado.Datos!.Titulo}\" fue prestado correctamente."
            : resultado.Mensaje ?? "La API no confirmó el préstamo.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Devolver(int id, CancellationToken cancellationToken)
    {
        var resultado = await librosApi.DevolverAsync(id, cancellationToken);
        TempData["TipoMensaje"] = resultado.Exitoso ? "success" : "danger";
        TempData["Mensaje"] = resultado.Exitoso
            ? $"El libro \"{resultado.Datos!.Titulo}\" fue devuelto correctamente."
            : resultado.Mensaje ?? "La API no confirmó la devolución.";

        return RedirectToAction(nameof(Index));
    }
}
