# Proyecto Biblioteca

## Objetivo de esta documentación

Este documento explica, paso a paso, cómo funciona el proyecto y dónde se encuentra el código de la tarea sobre controladores, acciones y vistas en ASP.NET Core MVC.

La tarea consiste en agregar una nueva página que tenga:

- Un enlace en el menú.
- Una acción nueva en `HomeController`.
- Una vista `.cshtml` asociada.
- Un título.
- Contenido descriptivo.
- Un encabezado.
- Dos párrafos.
- Una lista.

La página nueva creada para cumplir la tarea se llama **Recomendaciones de lectura**.

---

## 1. Tipo de proyecto

Este proyecto utiliza **ASP.NET Core MVC** con .NET 10.

La sigla MVC significa:

- **Model:** representa los datos de la aplicación.
- **View:** contiene el HTML que ve el usuario.
- **Controller:** recibe las solicitudes y decide qué vista devolver.

El flujo de una página es:

```text
Usuario pulsa un enlace
		↓
HomeController recibe la solicitud
		↓
La acción Recomendaciones() se ejecuta
		↓
MVC busca Views/Home/Recomendaciones.cshtml
		↓
El navegador muestra la vista
```

---

## 2. Archivos de la tarea

### Controlador

Archivo:

```text
Controllers/HomeController.cs
```

Revisa aproximadamente las líneas **24 a 34**:

```csharp
public IActionResult Recomendaciones()
{
	return View();
}
```

La acción es un método público que devuelve `IActionResult`. `return View()` indica que MVC debe buscar una vista con el mismo nombre de la acción.

Por eso la acción:

```csharp
Recomendaciones()
```

busca esta vista:

```text
Views/Home/Recomendaciones.cshtml
```

Los comentarios que explican esta relación se encuentran encima de la acción.

### Vista

Archivo:

```text
Views/Home/Recomendaciones.cshtml
```

Partes importantes:

- Líneas 1 a 4: define el título de la página.
- Línea 7: comienza la sección principal HTML.
- Líneas 13 a 15: encabezado principal `h1`.
- Líneas 18 a 21: primer párrafo.
- Líneas 24 a 28: segundo párrafo.
- Líneas 34 a 39: lista de recomendaciones.
- Líneas 42 a 44: enlace para regresar al inicio.

La vista usa clases de Bootstrap como:

```html
container
py-4
display-5
fw-bold
card
list-group
btn btn-primary
```

Estas clases ayudan a crear un diseño responsive sin escribir todo el CSS manualmente.

### Menú de navegación

Archivo:

```text
Views/Shared/_Layout.cshtml
```

Revisa aproximadamente las líneas **38 a 45**:

```razor
<a asp-controller="Home" asp-action="Recomendaciones">
	Recomendaciones
</a>
```

`asp-controller="Home"` indica que el enlace apunta a `HomeController`.

`asp-action="Recomendaciones"` indica que debe ejecutarse la acción `Recomendaciones()`.

El enlace genera una URL similar a:

```text
/Home/Recomendaciones
```

---

## 3. Cómo probar la tarea

1. Ejecuta el proyecto desde Visual Studio con el botón **https**.
2. Abre la aplicación en el navegador.
3. Pulsa **Recomendaciones** en el menú.
4. Comprueba que se muestran:
   - El título.
   - Un encabezado.
   - Dos párrafos.
   - Una lista.
5. También puedes abrir directamente:

```text
https://localhost:7003/Home/Recomendaciones
```

Si el proyecto utiliza HTTP:

```text
http://localhost:5141/Home/Recomendaciones
```

---

## 4. Otras páginas del proyecto

Las páginas existentes también utilizan el mismo patrón MVC:

```text
Views/Home/AboutUS.cshtml       → HomeController.AboutUs()
Views/Home/Servicios.cshtml     → HomeController.Servicios()
Views/Home/Contact.cshtml       → HomeController.Contact()
Views/Home/Privacy.cshtml       → HomeController.Privacy()
```

La coincidencia entre el nombre de la acción y el nombre de la vista es importante.

Por ejemplo:

```csharp
public IActionResult Contact()
{
	return View();
}
```

busca:

```text
Views/Home/Contact.cshtml
```

---

## 5. Catálogos y APIs

El proyecto también tiene integraciones con APIs externas.

### Open Library

Archivos principales:

```text
Services/OpenLibraryService.cs
Models/OpenLibraryBook.cs
Models/OpenLibrarySearchResponse.cs
Controllers/Catalogo.cs
Views/Catalogo/Index.cshtml
```

Esta integración consulta datos bibliográficos como título, autor, ISBN y portada.

### Gutendex

Archivos principales:

```text
Services/GutendexService.cs
Models/GutendexBook.cs
Models/GutendexAuthor.cs
Models/GutendexApiResponse.cs
Controllers/GutendexController.cs
Views/Gutendex/Index.cshtml
Views/Gutendex/Detalle.cshtml
```

La página de Gutendex puede abrirse desde:

```text
/Gutendex
```

La API se registra en `Program.cs` mediante `HttpClient`:

```csharp
builder.Services.AddHttpClient<GutendexService>(client =>
{
	client.BaseAddress = new Uri("https://gutendex.com/");
});
```

La lógica de consumo de la API está en `Services`, no en `wwwroot` ni directamente en la vista.

---

## 6. Reglas importantes de MVC

### No colocar lógica de negocio en la vista

La vista debe encargarse principalmente de mostrar HTML. Las llamadas a APIs deben estar en servicios.

### Los nombres deben coincidir

Esta relación es necesaria:

```text
Controlador: HomeController
Acción: Recomendaciones()
Vista: Views/Home/Recomendaciones.cshtml
```

### El menú usa Tag Helpers

Estos atributos:

```razor
asp-controller="Home"
asp-action="Recomendaciones"
```

son procesados por ASP.NET Core para generar el enlace correcto.

---

## 7. Derechos de autor

Gutendex y Project Gutenberg proporcionan información y enlaces a libros, pero no se debe asumir que todos los libros pueden distribuirse o prestarse legalmente en Costa Rica.

La aplicación:

- No descarga automáticamente archivos.
- No almacena libros digitales.
- Mantiene los enlaces originales.
- Muestra un estado de derechos pendiente de verificar.
- No debe habilitar préstamos digitales sin comprobar la licencia correspondiente.

---

## 8. Entrega en GitHub

Para guardar esta tarea en GitHub:

```powershell
git status
git add Controllers/HomeController.cs Views/Shared/_Layout.cshtml Views/Home/Recomendaciones.cshtml Documentacion/README.md
git commit -m "Agrega pagina de recomendaciones y documentacion"
git push origin main
```

Después verifica que GitHub contenga:

```text
Controllers/HomeController.cs
Views/Shared/_Layout.cshtml
Views/Home/Recomendaciones.cshtml
Documentacion/README.md
```

---

## Resumen

La tarea se completa porque:

- Se agregó una nueva acción en `HomeController`.
- Se creó la vista `Recomendaciones.cshtml`.
- Se agregó un enlace en el menú.
- La vista tiene un encabezado.
- La vista tiene dos párrafos.
- La vista tiene una lista.
- Se agregaron comentarios para explicar el código.
- Se documentaron los archivos y las líneas importantes.
