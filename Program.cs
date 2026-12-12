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
            Console.WriteLine("Agregar tarea");
            break;

        case 2:
            Console.WriteLine("Listar tareas");
            break;

        case 3:
            Console.WriteLine("Marcar tarea como hecha");
            break;

        case 4:
            Console.WriteLine("Eliminar tarea");
            break;

        case 5:
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("Opcion no valida");
            break;
    }
}