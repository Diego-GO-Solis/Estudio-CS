//Practica Etapa 2 - calculadora basica
double num1, num2;
int p;
bool siEs = true;

while (true)
{
    Console.WriteLine("Calculadora basica");
    Console.WriteLine("1. Suma " + "\n" + "2. Resta" + "\n" + "3. Multiplicacion" + "\n" + "4. Division"+ "\n"+ "5. Salir");    

    if (int.TryParse(Console.ReadLine(), out p))
    {
        if (p >= 1 && p <= 4)
        {
            Console.WriteLine("Ingrese el primer numero");
            if (!double.TryParse(Console.ReadLine(), out num1)) {
                Console.WriteLine("Ingrese un valor o numero admitido\n");
                continue;
            }

            Console.WriteLine("Ingrese el segundo numero");
            if(!double.TryParse(Console.ReadLine(), out num2))
            {
                Console.WriteLine("Ingrese un valor o numero admitido\n");
                continue;
            }

            if (p == 1)
            {
                Console.WriteLine($"La suma de {num1} y {num2} es: " + (num1 + num2) + "\n");
            }
            else if (p == 2)
            {
                Console.WriteLine($"La resta de {num1} y {num2} es:" + (num1 - num2) + "\n");
            }
            else if (p == 3)
            {
                Console.WriteLine($"La multiplicacion de {num1} y {num2} es:" + (num1 * num2) + "\n");
            }
            else if (p == 4)
            {
                if (num1 != 0 || num2 != 0)
                {
                    Console.WriteLine($"La divicion de {num1} y {num2} es:" + (num1 / num2) + "\n");

                }
                else
                {
                    Console.WriteLine("No se puede dividir entre 0\n");
                    continue;
                }
            }
            else if (p == 5)
            {
                Console.WriteLine("Gracias por usar la calculadora+ \n");
                break;
            }
            else
            {
                Console.WriteLine($"Elija un numero valido" + "\n");
            }
        }
        else
        {
            Console.WriteLine("Ingrese un valor admitido\n");
        }
    }
    else
    {
        Console.WriteLine("Ingrese un numero \n");
    }
}