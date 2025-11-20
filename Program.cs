using System;
using System.Reflection.Metadata;
namespace CSharpHelloWorldApp
{
    class HelloWorld
    {
        static void Main(string[] args)
        {
            // imprime "Hello, World!"  en la consola
            Console.WriteLine("Hello, World!");
            /* Comentario de varias líneas
             * para explicar el código
             */

            string saludo = "esto es una cadena de texto";// declara una variable de tipo cadena llamada saludo
            saludo = "Nuevo valor de la cadena";// asigna un nuevo valor a la variable saludo
            Console.WriteLine(saludo);// imprime el valor de la variable saludo en la consola

            int numero = 10;// declara una variable entera llamada numero y le asigna el valor 10
            numero = numero + 5;// suma 5 al valor de numero
            Console.WriteLine("El valor del número es: " + numero);// imprime el valor de numero en la consola
            Console.WriteLine(numero - 3);// imprime el resultado de restar 3 a numero en la consola
            Console.WriteLine(numero);// imprime el valor actual de numero en la consola

            float numeroDecimal = 5.5f;// declara una variable de tipo float llamada numeroDecimal y le asigna el valor 5.5
                                       //la f al final del número indica que es un valor de tipo float
            Console.WriteLine("El valor del número decimal es: " + numeroDecimal); // imprime el valor de numeroDecimal en la consola
            numeroDecimal = numeroDecimal + 2.3f;// suma 2.3 al valor de numeroDecimal
            Console.WriteLine("El valor del número decimal es: " + numeroDecimal);// imprime el valor de numeroDecimal en la consola

            double numeroDecimalDoble = 10.99;// declara una variable de tipo double llamada numeroDecimalDoble y le asigna el valor 10.99
            Console.WriteLine("El valor del número decimal doble es: " + numeroDecimalDoble);// imprime el valor de numeroDecimalDoble en la consola

            //la diferencia entre float y double es la precisión, double tiene mayor precisión que float

            Console.WriteLine(numero + numeroDecimal + numeroDecimalDoble);// imprime la suma de numero, numeroDecimal y numeroDecimalDoble en la consola

            bool esVerdadero = true;// declara una variable booleana llamada esVerdadero y le asigna el valor true
            Console.WriteLine("El valor de esVerdadero es: " + esVerdadero);// imprime el valor de esVerdadero en la consola
        }
    }
}