List<string> tareas = new List<string>();
List<int> prioridades = new List<int>();
List<bool> completadas = new List<bool>();

int opcion = 0;

while (opcion != 5)
{
    Console.WriteLine("\n--- GESTOR DE TAREAS ---");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar tarea como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opcion: ");

    opcion = int.Parse(Console.ReadLine());

    switch (opcion)
    {
        case 1:
    Console.Write("Ingrese el nombre de la tarea: ");
    string nombre = Console.ReadLine() ?? "";

    while (nombre.Trim() == "")
    {
        Console.Write("El nombre no puede estar vacio. Ingrese nuevamente: ");
        nombre = Console.ReadLine() ?? "";
    }

    Console.WriteLine("Seleccione la prioridad:");
    Console.WriteLine("1. Alta");
    Console.WriteLine("2. Media");
    Console.WriteLine("3. Baja");
    Console.Write("Prioridad: ");

    int.TryParse(Console.ReadLine(), out int prioridad);

    while (prioridad < 1 || prioridad > 3)
    {
        Console.WriteLine("Prioridad no valida. Ingrese un numero del 1 al 3:");
        int.TryParse(Console.ReadLine(), out prioridad);
    }

    tareas.Add(nombre);
    prioridades.Add(prioridad);
    completadas.Add(false);

    Console.WriteLine("\nTarea agregada correctamente.");
Console.WriteLine("Nombre: " + nombre);
Console.WriteLine("Prioridad: " + prioridad);
Console.WriteLine("Estado: Pendiente");
    break;

        case 2:
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
    }
    else
    {
        Console.WriteLine("\n--- LISTA DE TAREAS ---");

        for (int prioridadActual = 1; prioridadActual <= 3; prioridadActual++)
        {
            for (int i = 0; i < tareas.Count; i++)
            {
                if (prioridades[i] == prioridadActual)
                {
                    string estado;

                    if (completadas[i])
                    {
                        estado = "Completada";
                    }
                    else
                    {
                        estado = "Pendiente";
                    }

                    Console.WriteLine((i + 1) + ". " + tareas[i]);
                    Console.WriteLine("Prioridad: " + prioridades[i]);
                    Console.WriteLine("Estado: " + estado);
                    Console.WriteLine("--------------------");
                }
            }
        }
    }
    break;

        case 3:
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas registradas.");
    }
    else
    {
        Console.WriteLine("\n--- TAREAS ---");

        for (int i = 0; i < tareas.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + tareas[i]);
        }

        Console.Write("Ingrese el numero de la tarea completada: ");
        int numero = int.Parse(Console.ReadLine() ?? "0");

        if (numero >= 1 && numero <= tareas.Count)
        {
            completadas[numero - 1] = true;
            Console.WriteLine("Tarea marcada como completada.");
        }
        else
        {
            Console.WriteLine("Numero de tarea no valido.");
        }
    }
    break;
        case 4:
    if (tareas.Count == 0)
    {
        Console.WriteLine("No hay tareas para eliminar.");
    }
    else
    {
        Console.WriteLine("\n--- TAREAS ---");

        for (int i = 0; i < tareas.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + tareas[i]);
        }

        Console.Write("Ingrese el numero de la tarea que desea eliminar: ");
        int numero = int.Parse(Console.ReadLine() ?? "0");

        if (numero >= 1 && numero <= tareas.Count)
        {
            tareas.RemoveAt(numero - 1);
            prioridades.RemoveAt(numero - 1);
            completadas.RemoveAt(numero - 1);

            Console.WriteLine("Tarea eliminada correctamente.");
        }
        else
        {
            Console.WriteLine("Numero de tarea no valido.");
        }
    }
    break;

        case 5:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opcion no valida");
            break;
    }
}