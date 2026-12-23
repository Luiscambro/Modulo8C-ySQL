using System.Net.Http.Json;
using System.Text.Json;
using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Services;

public sealed record ResultadoApi<T>(bool Exitoso, T? Datos, string? Mensaje);

// Centraliza la comunicación HTTP de MVC con la API de libros.
public class LibrosApiService(HttpClient httpClient)
{
    public Task<ResultadoApi<List<Libro>>> ObtenerLibrosAsync(CancellationToken cancellationToken = default)
    {
        return EnviarAsync<List<Libro>>(HttpMethod.Get, "api/libros", cancellationToken);
    }

    public Task<ResultadoApi<Libro>> PrestarAsync(int id, CancellationToken cancellationToken = default)
    {
        return EnviarAsync<Libro>(HttpMethod.Post, $"api/libros/{id}/prestar", cancellationToken);
    }

    public Task<ResultadoApi<Libro>> DevolverAsync(int id, CancellationToken cancellationToken = default)
    {
        return EnviarAsync<Libro>(HttpMethod.Post, $"api/libros/{id}/devolver", cancellationToken);
    }

    private async Task<ResultadoApi<T>> EnviarAsync<T>(
        HttpMethod metodo,
        string ruta,
        CancellationToken cancellationToken)
    {
        try
        {
            using var solicitud = new HttpRequestMessage(metodo, ruta);
            using var respuesta = await httpClient.SendAsync(solicitud, cancellationToken);

            if (!respuesta.IsSuccessStatusCode)
            {
                var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>(
                    cancellationToken: cancellationToken);
                var mensaje = problema?.Detail ?? problema?.Title
                    ?? $"La API respondió con el estado {(int)respuesta.StatusCode}.";

                return new ResultadoApi<T>(false, default, mensaje);
            }

            var datos = await respuesta.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            return datos is null
                ? new ResultadoApi<T>(false, default, "La API devolvió una respuesta vacía.")
                : new ResultadoApi<T>(true, datos, null);
        }
        catch (HttpRequestException)
        {
            return new ResultadoApi<T>(false, default, "No fue posible comunicarse con la API de libros.");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return new ResultadoApi<T>(false, default, "La API de libros tardó demasiado en responder.");
        }
        catch (JsonException)
        {
            return new ResultadoApi<T>(false, default, "La API de libros devolvió una respuesta inválida.");
        }
    }
}
