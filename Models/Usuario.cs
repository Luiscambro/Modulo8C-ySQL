using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;

public class Usuario
{
    [Required(ErrorMessage = "La identificación es obligatoria.")]
    [Display(Name = "Identificación")]
    public string Id { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [Display(Name = "Apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [Display(Name = "Teléfono")]
    public string Telefono { get; set; } = string.Empty;

    [Display(Name = "Activo")]
    public bool Activo { get; set; }
}
