using System.Net.Http.Json;
using System.Text.Json;
using Biblioteca.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Services;

public sealed record ResultadoApi<T>(bool Exitoso, T? Datos, string? Mensaje);

// Centraliza la comunicación HTTP de MVC con la API de libros.
public class LibrosApiService(HttpClient httpClient, ILogger<LibrosApiService> logger)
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
        int? codigoHttp = null;

        try
        {
            using var solicitud = new HttpRequestMessage(metodo, ruta);
            using var respuesta = await httpClient.SendAsync(solicitud, cancellationToken);
            codigoHttp = (int)respuesta.StatusCode;

            if (!respuesta.IsSuccessStatusCode)
            {
                string? mensaje;
                try
                {
                    var problema = await respuesta.Content.ReadFromJsonAsync<ProblemDetails>(
                        cancellationToken: cancellationToken);
                    mensaje = problema?.Detail ?? problema?.Title;
                }
                catch (JsonException exception)
                {
                    logger.LogWarning(exception,
                        "La API respondió HTTP {StatusCode} a {Method} {Route}; el cuerpo de error no era JSON válido.",
                        codigoHttp, metodo, ruta);
                    mensaje = null;
                }

                mensaje ??= $"La API respondió con el estado HTTP {codigoHttp}.";
                logger.LogWarning(
                    "La API respondió HTTP {StatusCode} a {Method} {Route}: {Message}",
                    codigoHttp, metodo, ruta, mensaje);
                return new ResultadoApi<T>(false, default, mensaje);
            }

            var datos = await respuesta.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
            if (datos is null)
            {
                logger.LogError(
                    "La API respondió HTTP {StatusCode} a {Method} {Route}, pero el cuerpo estaba vacío.",
                    codigoHttp, metodo, ruta);
                return new ResultadoApi<T>(false, default, "La API devolvió una respuesta vacía.");
            }

            logger.LogDebug("La API respondió HTTP {StatusCode} a {Method} {Route}.", codigoHttp, metodo, ruta);
            return new ResultadoApi<T>(true, datos, null);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception,
                "Error HTTP al llamar a {ApiBaseAddress}{Route} con {Method}. Código asociado: {StatusCode}.",
                httpClient.BaseAddress, ruta, metodo, exception.StatusCode);
            return new ResultadoApi<T>(false, default, "No fue posible comunicarse con la API de libros.");
        }
        catch (TaskCanceledException exception) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogError(exception,
                "Tiempo de espera agotado al llamar a {ApiBaseAddress}{Route} con {Method}.",
                httpClient.BaseAddress, ruta, metodo);
            return new ResultadoApi<T>(false, default, "La API de libros tardó demasiado en responder.");
        }
        catch (JsonException exception)
        {
            logger.LogError(exception,
                "La API respondió con JSON inválido a {Method} {Route}. Código HTTP: {StatusCode}.",
                metodo, ruta, codigoHttp);
            return new ResultadoApi<T>(false, default, "La API de libros devolvió una respuesta inválida.");
        }
    }
}
