using Usuarios;

// Conseguir Listas de Tareas
List<Usuario> ListaUsuarios =           await UsuarioService.GetUsuariosAsync();
List<Usuario> Lista5Usuarios =          ListaUsuarios.Where(U => (U.id <= 5)).ToList();
// Escribir las Usuarios Pendientes y Completas en la Consola
Console.WriteLine("Usuarios:");    UsuarioService.MostrarLista(Lista5Usuarios);

// Guardar las Usuarios en un archivo Usuarios.json
UsuarioService.GenerarJSON(ListaUsuarios);