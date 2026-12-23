# Solución Biblioteca

La solución contiene la aplicación ASP.NET Core MVC `Biblioteca` y la API ASP.NET Core `LibrosApi`. Ambos proyectos están dentro de este repositorio Git y se cargan desde `Biblioteca.slnx`.

## Ejecutar desde Visual Studio

1. Abre `Biblioteca.slnx`.
2. En **Configurar proyectos de inicio**, selecciona **Varios proyectos de inicio**.
3. Configura `LibrosApi` con la acción **Iniciar** y el perfil `http`.
4. Configura `Biblioteca` con la acción **Iniciar** y el perfil `http`.
5. Inicia la solución. La API escucha en `http://localhost:5213` y MVC en `http://localhost:5141`.

En MVC, la URL de la API se configura en `appsettings.json` como `LibrosApi:BaseUrl`.

## Ejecutar desde la terminal

Desde esta carpeta, en terminales separadas:

```powershell
dotnet run --project .\LibrosApi\LibrosApi.csproj --launch-profile http
dotnet run --project .\Biblioteca.csproj --launch-profile http
```

Abre `http://localhost:5141/Libros` para consultar el catálogo y probar préstamos y devoluciones.

## Compilar

```powershell
dotnet build .\Biblioteca.slnx
```

Los libros y su disponibilidad se conservan en memoria en la API y se reinician al detenerla.
