namespace BlazorApiGrid.Models;

/// <summary>
/// Representa cada elemento devuelto por la API, según la estructura de ejemplo:
/// { "Codigo": 29, "Descripcion": "Ajuste al Inventario", "VActiva": false }
/// </summary>
public class RegistroApi
{
    public int Codigo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public bool VActiva { get; set; }
}
