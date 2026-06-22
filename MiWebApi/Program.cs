using Jokes;

// Conseguir Joke
Joke ObjetoJoke = await JokeService.GetJokeAsync();

// Escribir el Joke
JokeService.MostrarJoke(ObjetoJoke);

// Guardar el Joke en un archivo joke.json
JokeService.GenerarJSON(ObjetoJoke);