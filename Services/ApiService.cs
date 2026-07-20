using System.Net.Http.Json;
using BlazorApiGrid.Models;
using Microsoft.AspNetCore.Components;

namespace BlazorApiGrid.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly NavigationManager _navigationManager;

    public ApiService(HttpClient httpClient, IConfiguration configuration, NavigationManager navigationManager)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _navigationManager = navigationManager;
    }

    public async Task<List<RegistroApi>> ObtenerRegistrosAsync()
    {
        // El API se consume del mismo host donde corre esta app Blazor
        // (self-hosted), asi que el BaseAddress se resuelve en tiempo de
        // ejecucion contra la URL actual del servidor (localhost:puerto).
        // Si en el futuro el reto entrega una URL real, basta con volver a
        // fijar client.BaseAddress desde appsettings.json (ApiSettings:BaseUrl).
        if (_httpClient.BaseAddress is null)
        {
            _httpClient.BaseAddress = new Uri(_navigationManager.BaseUri);
        }

        var endpoint = _configuration["ApiSettings:Endpoint"] ?? "api/tipos-transaccion";

        var resultado = await _httpClient.GetFromJsonAsync<List<RegistroApi>>(endpoint);

        return resultado ?? new List<RegistroApi>();
    }
}
