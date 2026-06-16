using System.Text.Json;
using System.Text.Json.Serialization;
namespace Tareas;

public class Tarea {
    [JsonPropertyName("userId")]
    public int UserID { get; set; }

    [JsonPropertyName("id")]
    public int ID { get; set; }

    [JsonPropertyName("title")]
    public string? Titulo { get; set; }

    [JsonPropertyName("completed")]
    public bool Completado { get; set; }
}


public class TareaService {
    private static readonly HttpClient Client = new HttpClient();

    public static async Task<List<Tarea>> GetTareasAsync() {
        string URL = "https://jsonplaceholder.typicode.com/todos/";

        Console.WriteLine("Consiguiendo tareas");       HttpResponseMessage Response = await Client.GetAsync(URL);
        Console.WriteLine("Verificando Status Code");   Response.EnsureSuccessStatusCode();
        Console.WriteLine("Leyendo Response Body");     string ResponseBody = await Response.Content.ReadAsStringAsync();
        Console.WriteLine("Deserealizando JSON\n");     List<Tarea>? ListaTareas = JsonSerializer.Deserialize<List<Tarea>>(ResponseBody);

        return ListaTareas ?? new List<Tarea>();
    }

    public static void MostrarLista(List<Tarea> ListaTareas) {
        foreach (Tarea T in ListaTareas) {
            Console.Write($"UserID: {T.UserID, -2} | ");
            Console.Write($"ID: {T.ID, -3} | ");
            Console.Write($"Titulo: {T.Titulo, -80} | ");
            Console.Write($"Completado: {(T.Completado ? "Completado" : "Pendiente")}\n");
        }
    }

    public static void GenerarJSON(List<Tarea> ListaTareas) {
        string JSON_Tareas = JsonSerializer.Serialize(ListaTareas);
        File.WriteAllText("tareas.json", JSON_Tareas);
    }
}