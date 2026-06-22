using System.Text.Json;
namespace Jokes;

public class JokeService {
    private static readonly HttpClient Client = new HttpClient();

    public static async Task<Joke> GetJokeAsync() {
        string URL = "https://official-joke-api.appspot.com/random_joke";

        Console.WriteLine("Consiguiendo un Joke");      HttpResponseMessage Response = await Client.GetAsync(URL);
        Console.WriteLine("Verificando Status Code");   Response.EnsureSuccessStatusCode();
        Console.WriteLine("Leyendo Response Body");     string ResponseBody = await Response.Content.ReadAsStringAsync();
        Console.WriteLine("Deserealizando JSON\n");     Joke? ObjetoJoke = JsonSerializer.Deserialize<Joke>(ResponseBody);

        return ObjetoJoke ?? new Joke();
    }

    public static void MostrarJoke(Joke ObjetoJoke) {
        Console.WriteLine(ObjetoJoke.setup);
        Thread.Sleep(2000); // Para esperar 2 segundos
        Console.WriteLine(ObjetoJoke.punchline);
    }

    public static void GenerarJSON(Joke ObjetoJoke) {
        string JSON_Joke = JsonSerializer.Serialize(ObjetoJoke);
        File.WriteAllText("joke.json", JSON_Joke);
    }
}