/*Crear un menu de opciones para  el usiario
1. Sumar dos numeros 
2.Restar dos numeros
3. Multiplicar dos numeros
4. Dividir dos numeros
5. Salir*/

int num1, num2, resultado;
string opcion;

Console.WriteLine("Seleccione una opcion:");
Console.WriteLine("1. Sumar dos numeros");
Console.WriteLine("2. Restar dos numeros");
Console.WriteLine("3. Multiplicar dos numeros");
Console.WriteLine("4. Dividir dos numeros");
Console.WriteLine("5. Salir");
do
{
    Console.WriteLine("Ingrese una opcion:");
    opcion = Console.ReadLine()!;
} while (opcion != "1" && opcion != "2" && opcion != "3" && opcion != "4" && opcion != "5");


switch (opcion)
{
    case "1":
            break;
    case "2":
        break;
    case "3":
        break;
    case "4":
        break;
    case "5":
        Console.WriteLine("Saliendo del programa...");
        break;
    default:
        Console.WriteLine("Opcion no valida.");
        break;
}