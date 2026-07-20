# BlazorApiGrid

Aplicación Blazor Web App (.NET 8, render interactivo del lado del servidor) que consume una API REST y muestra los datos en una tabla/grilla.

## Cómo está armado (importante)
No existía todavía una URL real de API para este reto, así que el mismo proyecto expone su propio endpoint REST (`GET /api/tipos-transaccion`, definido en `Program.cs`) que lee los datos de `Data/registros.json` y los devuelve como JSON — igual que lo haría un controlador conectado a una base de datos real.

La página Blazor (`Home.razor`) **no lee el archivo directamente**: llama a ese endpoint por HTTP a través de `IApiService`/`HttpClient`, tal como pide el enunciado ("conectarse y consumir un API REST"). Es decir, sí hay una llamada HTTP real de por medio, solo que el servidor que responde es el mismo proceso.

Si más adelante el reclutador entrega una URL real, el cambio es de una sola línea: agregar `"BaseUrl": "https://esa-url.com/"` dentro de `ApiSettings` en `appsettings.json`. `Program.cs` ya está preparado para usarla si existe.

## Requisitos
- .NET 8 SDK instalado (`dotnet --version` debe mostrar 8.x)

## Ejecutar
```bash
cd BlazorApiGrid
dotnet restore
dotnet run
```

Abre la URL que indique la consola (por ejemplo `https://localhost:7000`). Vas a ver la tabla con los 3 registros de ejemplo, obtenidos vía HTTP desde `/api/tipos-transaccion`.

Puedes probar el endpoint por separado en el navegador o con curl:
```bash
curl https://localhost:7000/api/tipos-transaccion
```

## Estructura del proyecto
- `Data/registros.json` — datos de ejemplo que simulan lo que devolvería la API real. Edítalo libremente para probar más casos (agregar filas, cambiar `VActiva`, etc.).
- `Program.cs` — registra Razor Components, el `HttpClient` tipado, y el endpoint minimal API `GET /api/tipos-transaccion` que lee y devuelve el JSON.
- `Models/RegistroApi.cs` — modelo que mapea `Codigo`, `Descripcion`, `VActiva`.
- `Services/ApiService.cs` — hace el `GET` REST al endpoint (resolviendo el host dinámicamente contra el propio servidor si no hay `BaseUrl` externa configurada) y deserializa la lista.
- `Components/Pages/Home.razor` — página `/` que inyecta `IApiService`, carga los datos en `OnInitializedAsync` y los pinta en una tabla HTML, con manejo de estados de carga y error.




