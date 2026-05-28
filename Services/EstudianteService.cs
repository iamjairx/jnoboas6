using System.Net.Http.Json;
using jnoboas6.Models;

namespace jnoboas6.Services;

public class EstudianteService
{
    private readonly HttpClient _http = new();
    private const string BaseUrl = "http://localhost/api/post.php";

    public async Task<List<Estudiante>> GetEstudiantesAsync()
    {
        try
        {
            return await _http.GetFromJsonAsync<List<Estudiante>>(BaseUrl)
                   ?? new List<Estudiante>();
        }
        catch { return new List<Estudiante>(); }
    }
}
