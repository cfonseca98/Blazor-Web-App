using System.Text.Json;
using BlazorApiGrid.Components;
using BlazorApiGrid.Models;
using BlazorApiGrid.Services;

var builder = WebApplication.CreateBuilder(args);

// Servicios de Razor Components (Blazor, modo interactivo servidor)
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// HttpClient tipado para consumir el API REST.
// Si appsettings.json define ApiSettings:BaseUrl (un API externo real), se usa esa.
// Si no, ApiService resuelve el BaseAddress en tiempo de ejecucion contra el
// propio host (self-hosted), simulando datos con un JSON local.
builder.Services.AddHttpClient<IApiService, ApiService>((sp, client) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var baseUrl = config["ApiSettings:BaseUrl"];

    if (!string.IsNullOrWhiteSpace(baseUrl))
    {
        client.BaseAddress = new Uri(baseUrl);
    }
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// ---------------------------------------------------------------------
// Endpoint REST que simula el API externo.
// Lee Data/registros.json y lo devuelve tal cual, como lo haria un
// controlador real conectado a una base de datos.
// ---------------------------------------------------------------------
app.MapGet("/api/tipos-transaccion", async () =>
{
    var rutaArchivo = Path.Combine(app.Environment.ContentRootPath, "Data", "registros.json");
    var contenido = await File.ReadAllTextAsync(rutaArchivo);

    var registros = JsonSerializer.Deserialize<List<RegistroApi>>(contenido, new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });

    return Results.Ok(registros);
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
