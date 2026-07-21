# Venta Plus - API REST (Proyecto 1)

Proyecto para NRC-5443 (Desarrollo de Aplicaciones Empresariales Avanzado). Migración del sistema Venta Plus de WCF a una arquitectura REST.

> El cliente web (Proyecto 2) vive en un repositorio separado: [`venta-plus-webclient`](https://github.com/Gonzas96/venta-plus-webclient) (Node.js + Express + EJS).

## Base del proyecto

Este proyecto se generó tomando como base la plantilla estándar de Visual Studio (**ASP.NET Web Application (.NET Framework) → Web API**), la misma estructura de `WebAPI_EquiposTecnologicos` (ejercicio de clase). Se conservó:

- La estructura completa (Areas/HelpPage, Content, Scripts, App_Start, Views/Home, etc.)
- El estilo de controlador basado en convención (`Get()`, `Get(id)`, `Post(...)`, `Put(id, ...)`, `Delete(id)` — sin atributos `[Route]`)

Lo que cambia respecto al ejemplo de clase:

- `EquiposController` (datos en memoria) → **`ProductosController`**, que usa **Entity Framework Code First** contra SQL Server en vez de una lista en memoria.
- `EquipoTecnologico` → **`Producto`**, con **Data Annotations** (`[Required]`, `[StringLength]`, `[Range]`, etc.)
- Se agregó `Data/VentaPlusDbContext.cs` (DbContext de Code First) y el paquete NuGet `EntityFramework`.
- Se agregó la sección `<connectionStrings>` y `<entityFramework>` en `Web.config`.

## Estructura

```
/VentaPlus.WebApi
    /Controllers/ProductosController.cs   -> CRUD REST contra SQL Server (EF Code First)
    /Controllers/HomeController.cs        -> Controlador MVC de la plantilla (no se usa para la API)
    /Models/Producto.cs                   -> Entidad con Data Annotations
    /Data/VentaPlusDbContext.cs           -> DbContext (Code First)
    /App_Start/WebApiConfig.cs            -> Registro de rutas de Web API
    Web.config                            -> connectionStrings + entityFramework + resto de la plantilla
VentaPlus.sln
```

## Requisitos

- Visual Studio 2019 o 2022 con la carga de trabajo "Desarrollo web y ASP.NET"
- SQL Server (instancia por defecto, Express, LocalDB, etc.)

## Pasos para levantar el proyecto

1. Clona el repositorio y abre `VentaPlus.sln` en Visual Studio.
2. Deja que Visual Studio restaure los paquetes NuGet (EntityFramework, Microsoft.AspNet.WebApi, Microsoft.AspNet.Mvc, bootstrap, jQuery, etc. — son los mismos de la plantilla original más `EntityFramework`). Si no lo hace automáticamente: clic derecho en la solución → **Restaurar paquetes NuGet**.
3. Abre `VentaPlus.WebApi/Web.config` y ajusta el `Data Source` de la cadena `VentaPlusDbContext` según tu instancia de SQL Server (por defecto usa `Data Source=.`, instancia por defecto — es la misma configuración que ya usas en tu proyecto `VentaPlusMVC`):
   ```xml
   <add name="VentaPlusDbContext"
        connectionString="Data Source=.;Initial Catalog=VentaPlusRestDB;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```
4. Compila la solución (Ctrl+Shift+B) para confirmar que no hay errores antes de tocar migraciones.
5. Clic derecho sobre `VentaPlus.WebApi` → **"Establecer como proyecto de inicio"** (debe quedar en negrita).

## Migraciones de Entity Framework (Code First) — flujo completo

Este repositorio **no** incluye la carpeta `Migrations`; la generas tú desde Visual Studio para tener tus propias capturas/scripts como evidencia de la Pregunta 3 del enunciado.

En **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes** (confirma que el "Default project" sea `VentaPlus.WebApi`):

```powershell
Enable-Migrations
Add-Migration InitialCreate
Update-Database
```

- `Enable-Migrations` crea la carpeta `Migrations` y el archivo `Configuration.cs`.
- `Add-Migration InitialCreate` genera el script de migración a partir del modelo (`Producto.cs`).
- `Update-Database` aplica la migración y crea la base de datos `VentaPlusRestDB` con la tabla `Productos`.

## Ejecutar la API

- Presiona **F5** (o Iniciar sin depurar). Visual Studio levantará el proyecto con IIS Express.
- Anota el puerto asignado (ej. `http://localhost:52301/`); lo necesitarás para configurar el cliente web.

## Endpoints REST

| Método | Ruta                     | Descripción                |
|--------|--------------------------|-----------------------------|
| GET    | `/api/productos`         | Lista todos los productos   |
| GET    | `/api/productos/{id}`    | Obtiene un producto por id  |
| POST   | `/api/productos`         | Crea un producto            |
| PUT    | `/api/productos/{id}`    | Actualiza un producto       |
| DELETE | `/api/productos/{id}`    | Elimina un producto         |

Ejemplo de body para POST/PUT:
```json
{
  "nombre": "Monitor LG 24 pulgadas",
  "descripcion": "Monitor Full HD IPS",
  "precio": 650.00,
  "stock": 12,
  "categoria": "Computo",
  "activo": true
}
```

Prueba los endpoints con **Postman** — captura los 5 métodos para la evidencia de la Pregunta 3.

## Notas

- CORS no está habilitado explícitamente en este `Web.config` (a diferencia de una versión anterior de este repo). Si al conectar el cliente Node.js/Express notas bloqueos de CORS en el navegador, avísame y lo agregamos.
