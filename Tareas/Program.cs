using Tareas;

// Conseguir Listas de Tareas
List<Tarea> ListaTareas =           await TareaService.GetTareasAsync();
List<Tarea> ListaTareasPendientes = ListaTareas.Where(T => !T.Completado).ToList();
List<Tarea> ListaTareasCompletas =  ListaTareas.Where(T => T.Completado).ToList();

// Escribir las Tareas Pendientes y Completas en la Consola
Console.WriteLine("Tareas Pendientes:");    TareaService.MostrarLista(ListaTareasPendientes);
Console.WriteLine("\nTareas Completas:");   TareaService.MostrarLista(ListaTareasCompletas);

// Guardar las Tareas en un archivo tareas.json
TareaService.GenerarJSON(ListaTareas);