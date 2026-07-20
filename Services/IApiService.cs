using BlazorApiGrid.Models;

namespace BlazorApiGrid.Services;

public interface IApiService
{
    Task<List<RegistroApi>> ObtenerRegistrosAsync();
}
