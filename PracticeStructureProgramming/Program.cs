
//Un menu que puede guardar cervezas en un array y mostrarlas (Ejercicio practico de programacion estructurada).
//PD: no me gusta la cerveza :)
int limitArray = 10;
var cervezas = new string[limitArray];
int num = 0;
int op = 0;


do
{
    //Menu
    Console.Clear();
    Menu();
    switch (op)
    {
        //Condicion para ingresar cerveza
        case 1:
            Console.Clear();
            if (num <= limitArray - 1)
            {
                IngresoCerveza();
            }
            else
            {
                Console.Clear();
                Console.WriteLine("Lo siento, llegaste al limite de ingresos\n");
            }
            break;


        //Mostrar cervezas
        case 2:
            VerCervezas(cervezas, num);
            break;
        
        //Salida del programa
        case 3:
            Console.Clear();
            Console.WriteLine("Saliendo del programa");
            break;
        
        //En caso de una opcion no valida
        default:
            Console.WriteLine("Opcion no valida");
            break;
    }
} while (op != 3);

void Menu()
{
    Console.WriteLine("----MENU DE OPCIONES----");
    Console.WriteLine("Opcion 1: Guardar cerveza");
    Console.WriteLine("Opcion 2: Ver cervezas");
    Console.WriteLine("Opcion 3: Salir");
    op = int.Parse(Console.ReadLine());
    Console.Clear();
}

void IngresoCerveza()
{
    Console.WriteLine("Ingrese una cerveza!!!");
    string ingreso = Console.ReadLine();
    cervezas[num] = ingreso;
    num++;
}


void VerCervezas(string[] cervezas,int num)
{
    Console.Clear();
    Console.WriteLine("----Cervezas----");
    for (int i = 0; i <= num; i++)
    {
        Console.WriteLine(cervezas[i]);
    }
    Console.WriteLine("Presiona una tecla para continuar");
    Console.ReadLine();
}