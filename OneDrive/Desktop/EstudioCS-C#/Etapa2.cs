/*
 * Etapa 2
 *  Estructura de control de flujo
 */

/*1. estrcutra if
*   Permite ejecutar un bloque de codigo solo si una 
*   condicion es verdadera.
*   
*   if(condicion){
*       #Codigo si la condicion es true
*   }
*   
*   Ejemplo:
*/
int edad = 18;
if(edad < 13){
    Console.WriteLine("1.  Eres un niño");

}else if(edad > 18){ //dar una condicion extra si la anterior es false
    Console.WriteLine("1.  Eres un adolecente");

}else{
    Console.WriteLine("1.  Eres un adulto");
}

/*
 *2. Operadores logicos y relaciones
 *  == : igual a
 *  != : Diferente de
 *  >  : Mayor que 
 *  <  : Menor que
 *  >= : Mayor o igual 
 *  <= : Menor o igual
 *  && : Y (AND)
 *  !  : No (Not)
 *  
 *  Ejemplo
 */
int edad2 = 20;
bool tieneCarnet = true;
if (edad >= 18 && tieneCarnet){
    Console.WriteLine("2.  Puedes pasar");
}

/*
 * 3. Estructura switch - Seleccion multiple
 *  Ideal cuando tenemos muchas opciones basadas en un 
 *  valor.
 *  
 *  switch(variable){
 *      case valor1:
 *          #Codigo
 *          break;
 *          
 *      case valor2:
 *          #Codigo
 *          brake;
 *          
 *      default:
 *          #Codigo
 *          break;
 * }
 *  Ejemplo
 */
int dia = 3;
String nombreDia;

switch (dia){
    case 1:
        nombreDia = "Lunes";
        break;

    case 2:
        nombreDia = "Martes";
        break;

    case 3:
        nombreDia = "Miercoles";
        break;

    default:
        nombreDia = "Dia invalido";
        break;
}
Console.WriteLine("3.  "+ nombreDia);

/*
 * 4. Bucles (for, while, do-while)
 * for -> Cuando sabes cuantas veces repetir
 */
for(int i = 1; i <= 5; i++)
{
    Console.WriteLine($"5.  Iteracion {i}");
}

// while -> Mientras una condicion sea verdadera 
int contador = 1;
while (contador <= 5)
{
    Console.WriteLine($"Contador: {contador}");
    contador++;
}

//do-while -> Se ejecuta al menos una vez
int num = 6;
do
{
    Console.WriteLine("4.  " + num);
    num--;
} while (num < 5);

/*
 * 5. Palabras claves utiles en bucles
 * break -> Sale del buvle inmediatamente
 * 
 * continue -> Salta al siguiente ciclo
 * Ejemplo con break
 */
for (int e = 1; e <= 10; e++)
{
    if (e == 5)   
        break;
    Console.WriteLine($"5.1.  {e}");//muestra: 1,2,3,4
}
// Ejemplo con continue
for(int f = 1; f <= 5; f++)
{
    if (f == 3)
        continue;
    Console.WriteLine($"5.2.  {f}");//muestra: 1,2,4,5
}


//Calculadora simple con menú
Console.WriteLine("=== Calculadora ===");
Console.WriteLine("1. Sumar");
Console.WriteLine("2. Restar");
Console.WriteLine("3. Multiplicar");
Console.WriteLine("4. Dividir");

Console.Write("Elige una opción (1-4): ");
int opcion = int.Parse(Console.ReadLine());

Console.Write("Ingresa el primer número: ");
double a = double.Parse(Console.ReadLine());

Console.Write("Ingresa el segundo número: ");
double b = double.Parse(Console.ReadLine());
//ingrese la logica