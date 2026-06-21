using System.Text.Json;
using Usuarios;

public class UsuarioService {
    private static readonly HttpClient Client = new HttpClient();

    public static async Task<List<Usuario>> GetUsuariosAsync() {
        string URL = "https://jsonplaceholder.typicode.com/users/";

        Console.WriteLine("Consiguiendo usuarios");     HttpResponseMessage Response = await Client.GetAsync(URL);
        Console.WriteLine("Verificando Status Code");   Response.EnsureSuccessStatusCode();
        Console.WriteLine("Leyendo Response Body");     string ResponseBody = await Response.Content.ReadAsStringAsync();
        Console.WriteLine("Deserealizando JSON\n");     List<Usuario>? ListaUsuarios = JsonSerializer.Deserialize<List<Usuario>>(ResponseBody);

        return ListaUsuarios ?? new List<Usuario>();
    }

    public static void MostrarLista(List<Usuario> ListaUsuarios) {
        foreach (Usuario U in ListaUsuarios) {
            Console.Write($"Nombre: {U.name, -25} | ");
            Console.Write($"Email: {U.email, -27} | ");
            if (U.address != null) {
                Console.Write($"Direccion: {U.address.street, -20} / ");
                Console.Write($"{U.address.suite, -15} / ");
                Console.Write($"{U.address.city}");
            }
            Console.Write("\n");
        }
    }

    public static void GenerarJSON(List<Usuario> ListaUsuarios) {
        string JSON_Usuarios = JsonSerializer.Serialize(ListaUsuarios);
        File.WriteAllText("usuarios.json", JSON_Usuarios);
    }
}