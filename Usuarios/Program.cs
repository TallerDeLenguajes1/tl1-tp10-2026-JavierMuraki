using Usuarios;

// Conseguir Listas de Tareas
List<Usuario> ListaUsuarios =           await UsuarioService.GetUsuariosAsync();
List<Usuario> Lista5Usuarios =          ListaUsuarios.Where(U => (U.id <= 5)).ToList();

// Escribir los primeros 5 Usuarios en la Consola
Console.WriteLine("Primeros 5 Usuarios:");    UsuarioService.MostrarLista(Lista5Usuarios);

// Guardar las Usuarios en un archivo usuarios.json
UsuarioService.GenerarJSON(ListaUsuarios);