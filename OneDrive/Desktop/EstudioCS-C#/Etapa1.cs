// 3. Tipos de Variables
        string Texto = "Hola";
        int Numero_enetro = 45; // y -5
        double Numero_decimal = 3.14;
        bool Verdad_Falso = true; // false
        char Un_Solos_Valor = 'A'; // '5'


        /*
         * La sintaxis basica para declarar una variable seria este
         *  Tipo Nombre = valor;
         *  string apellido = "Polanco";
         *  
         *  Ejemplo
         */
        string nombre1 = "Diego";
        int edad = 19;
        double altura = 1.62;
        bool esEstudiante = true;
        char inicial = 'D'
        Console.WriteLine(nombre1);
/*
 *  C# es sensible a mayusculas ya que 
 *  edad no es lo mismo que Edad
 */

//4. Operadores
        int suma = 5 + 3;       // 8
        int resta = 10 - 4;     // 6 
        int mult = 5 * 2;       // 10
        double div = 7.0 / 2;   // 3.5 (necesitas decimal)
        int resto = 10 % 3;     // 1 (lo que sobra al dividir)

        /*
         * Si hacemos 10 / 3 con un -int-, naturalemnte da 3 sin decimales,
         * para eso usamos double si queremos precision
         * - (double)10 / 3 -> 3.33... -
         */

        /*Comparacion
         * 
         * 5 == 5   true (igual)
         * 5 != 3   true (diferente)
         * 10 > 5   true ( 10 mayor que 5)
         * edad >= 18   true o false si edad es: mayor que, menor que
         */

        /*Logico
         * 
         * true && false    -> false (Y)
         * true || false    -> true (O)
         * !true            -> false (NO)
         */

        //5.Entrada y Salida
        //Mostrar en la pantalla
        Console.WriteLine("Texto con salto de linea");
        Console.Write("Texto sin salto de linea");

//Leer del usuario
Console.Write("Escribe tu nombre");
string nombre2 = Console.ReadLine(); //Console.ReadLine() siempre devuelte un string por defecto aunque sea un numero

        //6.Conversio de tipos
        String entrada = "19";
        int numero3 = int.Parse(entrada); // transforma el string a int
        

        //7.interpolación de cadenas (mejor que concatenar)
        /*
         * En lugar de
         */
        Console.WriteLine("hola" + nombre2 + ", tienes" + edad + " años.");
/*
 *  mejor Usamos
 */
Console.WriteLine($"Hola {nombre2}, tienes {edad} años.");
/*
 * El $ antes de las comillas activa la interpolacion,
 * las variables van entre {}
 */


//Ejercicio etapa 1
//1.
string nombre3 = "Juan";
        int edad2 = 19;
        double altura2 = 1.62;
        bool esEstudiante2 = true;

        //2.
        int añosVivido = edad2 * 365;
        Console.WriteLine($"tu tienes {edad2} años y has vivido {añosVivido} dias");

//3.
Console.WriteLine("Como te llamas?");
string nom = Console.ReadLine();
        Console.WriteLine(nom);

//4.
Console.WriteLine($"tu nombre es {nom}, tienes {edad2} años, tu estatura es {altura2}" +
    $" eres estudiante? {esEstudiante2} y tienes {añosVivido} dias vividos");
