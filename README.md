# Solución Biblioteca

La solución contiene la aplicación ASP.NET Core MVC `Biblioteca` y la API ASP.NET Core `LibrosApi`. Ambos proyectos están dentro de este repositorio Git y se cargan desde `Biblioteca.slnx`.

## Ejecutar desde Visual Studio

La solución incluye el perfil compartido `Biblioteca.slnLaunch`, que inicia primero `LibrosApi` y después `Biblioteca`. Los perfiles HTTP de cada proyecto están seleccionados localmente en sus archivos `.csproj.user`.

1. Abre `Biblioteca.slnx` en Visual Studio.
2. Selecciona **Biblioteca + LibrosApi (HTTP)** en el selector de inicio junto al botón verde.
3. Presiona **F5**. La API escucha en `http://localhost:5213` y MVC en `http://localhost:5141`.

Si el perfil no aparece, habilita **Tools > Options > Environment > Preview Features > Enable Multi-Project Launch Profiles** y vuelve a abrir la solución. También puedes abrir **Configure Startup Projects...**, elegir **Multiple startup projects** y establecer la acción **Start** para ambos proyectos, con `LibrosApi` primero; selecciona el perfil `http` para cada proyecto. Esta selección en el diálogo es local a Visual Studio.

En MVC, la URL de la API se configura en `appsettings.json` como `LibrosApi:BaseUrl`. El perfil HTTP compartido usa el puerto `5213` para la API y `5141` para MVC.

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
