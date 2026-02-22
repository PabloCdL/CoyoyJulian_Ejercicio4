Console.WriteLine("Tipo de incidente");
Console.WriteLine("1. Malware");
Console.WriteLine("2. Pishing");
Console.WriteLine("3. Acceso no autorizado");
Console.WriteLine("4. Fuga de informacion");
int opciones = int.Parse(Console.ReadLine());
switch (opciones)
{
    case 1: // malware
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        break;
    case 2: // Pishing
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        break;
    case 3: // Acceso no autorizado
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        break;
    case 4: // Fuga de informacion
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        break;
}