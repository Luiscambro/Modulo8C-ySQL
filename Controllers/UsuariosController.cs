using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Controllers;

public class UsuariosController : Controller
{
    // Los datos se conservan solo mientras la aplicación está en ejecución.
    private static readonly List<Usuario> Usuarios =
    [
        new Usuario { Id = "001234567", Nombre = "Ana", Apellidos = "García López", Telefono = "555-0101", Activo = true },
        new Usuario { Id = "A-987654", Nombre = "Carlos", Apellidos = "Rodríguez Pérez", Telefono = "555-0102", Activo = true },
        new Usuario { Id = "P-123456", Nombre = "María", Apellidos = "Fernández Ruiz", Telefono = "555-0103", Activo = false }
    ];

    [HttpGet]
    public IActionResult Index()
    {
        return View(Usuarios);
    }

    [HttpGet]
    public IActionResult Buscar(string? identificacion, string? nombre)
    {
        List<Usuario> resultados = [];
        var busquedaRealizada = !string.IsNullOrWhiteSpace(identificacion)
            || !string.IsNullOrWhiteSpace(nombre);

        if (!string.IsNullOrWhiteSpace(identificacion))
        {
            var usuario = Usuarios.FirstOrDefault(usuario =>
                string.Equals(usuario.Id, identificacion.Trim(), StringComparison.OrdinalIgnoreCase));

            if (usuario is not null)
            {
                resultados.Add(usuario);
            }
        }
        else if (!string.IsNullOrWhiteSpace(nombre))
        {
            resultados = Usuarios
                .Where(usuario => usuario.Nombre.Contains(nombre.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        ViewData["Identificacion"] = identificacion;
        ViewData["NombreBuscado"] = nombre;
        ViewData["BusquedaRealizada"] = busquedaRealizada;

        return View(resultados);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Usuario usuario)
    {
        if (!string.IsNullOrWhiteSpace(usuario.Id)
            && Usuarios.Any(registrado =>
                string.Equals(registrado.Id, usuario.Id.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            ModelState.AddModelError(nameof(usuario.Id), "Ya existe un usuario con esta identificación.");
        }

        if (!ModelState.IsValid)
        {
            return View(usuario);
        }

        usuario.Id = usuario.Id.Trim();
        usuario.Nombre = usuario.Nombre.Trim();
        usuario.Apellidos = usuario.Apellidos.Trim();
        usuario.Telefono = usuario.Telefono.Trim();
        Usuarios.Add(usuario);

        return RedirectToAction(nameof(Index));
    }
}
