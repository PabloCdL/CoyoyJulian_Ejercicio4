using System.Threading.Channels;

Console.WriteLine("Tipo de incidente");
Console.WriteLine("1. Malware");
Console.WriteLine("2. Pishing");
Console.WriteLine("3. Acceso no autorizado");
Console.WriteLine("4. Fuga de informacion");
int opciones = int.Parse(Console.ReadLine());
int opcion;
int opcion1;
int afectados;
switch (opciones)
{
    case 1: // malware
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        opcion = int.Parse(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de ususarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Medio");
                            Console.WriteLine("Llevar a colocar un antivirus"); //parametros a verificar el resultado
                        }else
                        {
                            Console.WriteLine("Caso bajo");
                            Console.WriteLine("Llevar a colocar un antivirus");
                        }     
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantiadd de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        { 
                        Console.WriteLine("Caso medio");
                        Console.WriteLine("Llevar a realizar un back-up");
                        Console.WriteLine("Formatear computadora");
                        }else
                        {
                            Console.WriteLine("Caso bajo");
                            Console.WriteLine("Lleve a dormatear las computadoras");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantdiad de usuarios afectados");
                        afectados=int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                        Console.WriteLine("Caso alto");
                        Console.WriteLine("Llevar a realizar un back-up y formatear la computadora");
                        }else
                        {
                            Console.WriteLine("Caso medio");
                            Console.WriteLine("Llevar a realizar un back-up y formatear la computadora");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        { 
                        Console.WriteLine("Caso critico");
                        Console.WriteLine("Guardar los archivos financieros en la nube, y formatear las computadoras");
                        }else
                        {
                            Console.WriteLine("Caso Medio");
                            Console.WriteLine("Guardar los archivos financieros en la nube y formatear las computadoras");
                        }
                        break;
                    default:
                        Console.WriteLine("opcion no valida");
                        break;
                }
                break;
            case 2: // servidor
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados =     int.Parse(Console.ReadLine());
                        if (afectados > 10) 
                        { 
                        Console.WriteLine("Caso critico");
                        Console.WriteLine("Verificar entre todo el servidor y realizar un reseteo");//parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Verificar entre todo el servidor y realizar un reseteo");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados  = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        { 
                        Console.WriteLine("Caso Critico");
                        Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados= int.Parse(Console.ReadLine());   
                        if (afectados > 10)
                        { 
                        Console.WriteLine("Caso Critica");
                        Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        { 
                        Console.WriteLine("Caso Critica");
                        Console.WriteLine("Aislar la informacion del servidor");
                        Console.WriteLine("Verificar el servidor");
                        Console.WriteLine("Preservar la evidencia");
                        Console.WriteLine("Resetear el servidor");
                        }else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion del servidor");
                            Console.WriteLine("Verificar el servidor");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Resetear el servidor");
                        }
                        break;
                    default:
                        Console.WriteLine("opcion no valida");
                        break;
                }
                break;
            case 3: //Base de datos
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso critico");
                            Console.WriteLine("Guardar los cambios de la base de datos, copia de seguraidad y formatear el equipo");//parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Guardar cambios y formatear la base de datos");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critico");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                            Console.WriteLine("Verificar la base de datos");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Formatear la base de datos");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                            Console.WriteLine("Verificar la base de datos");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Resetear la base de datos");
                        }
                        break;
                    default:
                        Console.WriteLine("opcion no valida");
                        break;
                }
                break;
            case 4: // finaciero
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso critico");
                            Console.WriteLine("Guardar los cambios de la base de datos, coppia de seguridad");//parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Guardar cambios y formatear la base de de los datos financieros");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critico");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                            Console.WriteLine("Verificar los datos financieros");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Formatear donde se tenga guardado los datos financieros");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                            Console.WriteLine("Verificar los datos financieros");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("formatear donde se tenga guardado los datos financieros");
                        }
                        break;
                }
                break;
            default:
                Console.WriteLine("opcion no valida");
                break;
        }
        break;
    default:
        Console.WriteLine("opcion no valida");
        break;
    case 2: // Pishing
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        opcion = int.Parse(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de ususarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Medio");
                            Console.WriteLine("Llevar a colocar un antivirus"); //parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso bajo");
                            Console.WriteLine("Llevar a colocar un antivirus");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantiadd de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso medio");
                            Console.WriteLine("Llevar a realizar un back-up");
                            Console.WriteLine("Formatear computadora");
                        }
                        else
                        {
                            Console.WriteLine("Caso bajo");
                            Console.WriteLine("Lleve a dormatear las computadoras");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantdiad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Llevar a realizar un back-up y formatear la computadora");
                        }
                        else
                        {
                            Console.WriteLine("Caso medio");
                            Console.WriteLine("Llevar a realizar un back-up y formatear la computadora");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso critico");
                            Console.WriteLine("Guardar los archivos financieros en la nube, y formatear las computadoras");
                        }
                        else
                        {
                            Console.WriteLine("Caso Medio");
                            Console.WriteLine("Guardar los archivos financieros en la nube y formatear las computadoras");
                        }
                        break;
                    default:
                        Console.WriteLine("opcion no valida");
                        break;
                }
                break;
            case 2: // servidor
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso critico");
                            Console.WriteLine("Verificar entre todo el servidor y realizar un reseteo");//parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Verificar entre todo el servidor y realizar un reseteo");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critico");
                            Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de el servidor (contension)");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion del servidor");
                            Console.WriteLine("Verificar el servidor");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Resetear el servidor");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion del servidor");
                            Console.WriteLine("Verificar el servidor");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Resetear el servidor");
                        }
                        break;
                    default:
                        Console.WriteLine("opcion no valida");
                        break;
                }
                break;
            case 3: //Base de datos
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso critico");
                            Console.WriteLine("Guardar los cambios de la base de datos, copia de seguraidad y formatear el equipo");//parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Guardar cambios y formatear la base de datos");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critico");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                            Console.WriteLine("Verificar la base de datos");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Formatear la base de datos");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de la base de datos");
                            Console.WriteLine("Verificar la base de datos");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Resetear la base de datos");
                        }
                        break;
                    default:
                        Console.WriteLine("opcion no valida");
                        break;
                }
                break;
            case 4: // finaciero
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso critico");
                            Console.WriteLine("Guardar los cambios de la base de datos, coppia de seguridad");//parametros a verificar el resultado
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Guardar cambios y formatear la base de de los datos financieros");
                        }
                        break;
                    case 2:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critico");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        break;
                    case 3:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                        }
                        break;
                    case 4:
                        Console.WriteLine("Ingrese la cantidad de usuarios afectados");
                        afectados = int.Parse(Console.ReadLine());
                        if (afectados > 10)
                        {
                            Console.WriteLine("Caso Critica");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                            Console.WriteLine("Verificar los datos financieros");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("Formatear donde se tenga guardado los datos financieros");
                        }
                        else
                        {
                            Console.WriteLine("Caso alto");
                            Console.WriteLine("Aislar la informacion de los datos financieros");
                            Console.WriteLine("Verificar los datos financieros");
                            Console.WriteLine("Preservar la evidencia");
                            Console.WriteLine("formatear donde se tenga guardado los datos financieros");
                        }
                        break;
                }
                break;
            default:
                Console.WriteLine("opcion no valida");
                break;
        }
        break;

    case 3: // Acceso no autorizado
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        opcion = int.Parse(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
            case 2:

                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        //parametros a verificar el resultado
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
            case 3:

                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        //parametros a verificar el resultado
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }

                break;
            case 4:

                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        //parametros a verificar el resultado
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
        }
        break;
    case 4: // Fuga de informacion
        Console.WriteLine("Activo afectado");
        Console.WriteLine("1. PC");
        Console.WriteLine("2. Servidor");
        Console.WriteLine("3. Base de datos");
        Console.WriteLine("4. Red");
        opcion = int.Parse(Console.ReadLine());
        switch (opcion)
        {
            case 1:
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
            case 2:
                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        //parametros a verificar el resultado
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
            case 3:

                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        //parametros a verificar el resultado
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
            case 4:

                Console.WriteLine("Datos comprendidos");
                Console.WriteLine("1. Ninguno");
                Console.WriteLine("2. Internos");
                Console.WriteLine("3. Personales");
                Console.WriteLine("4. Financieros");
                opcion1 = int.Parse(Console.ReadLine());
                switch (opcion1)
                {
                    case 1:
                        //parametros a verificar el resultado
                        break;
                    case 2:
                        break;
                    case 3:
                        break;
                    case 4:
                        break;
                }
                break;
        }
        break;
}