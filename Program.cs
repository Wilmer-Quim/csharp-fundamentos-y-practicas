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



            Console.WriteLine($"El valor de saludo es: {saludo}, el valor de numero es: {numero}, el valor de numeroDecimal es: {numeroDecimal}, el valor de numeroDecimalDoble es: {numeroDecimalDoble}, el valor de esVerdadero es: {esVerdadero}");// imprime los valores de todas las variables en la consola utilizando interpolación de cadenas

            var numeroEnteroInferido = 20;// declara una variable con tipo inferido llamada numeroEnteroInferido y le asigna el valor 20
            var numeroDecimalInferido = 15.75f;// declara una variable con tipo inferido llamada numeroDecimalInferido y le asigna el valor 15.75
            Console.WriteLine("El valor de numeroEnteroInferido es: " + numeroEnteroInferido);// imprime el valor de numeroEnteroInferido en la consola
            Console.WriteLine("El valor de numeroDecimalInferido es: " + numeroDecimalInferido);// imprime el valor de numeroDecimalInferido en la consola

            const string mensajeConstante = "Este es un mensaje constante";// declara una constante de tipo cadena llamada mensajeConstante
            Console.WriteLine(mensajeConstante);// imprime el valor de mensajeConstante en la consola
                                                //con const no se puede cambiar el valor de la variable después de su declaración
                                                //con const a diferencia de var, el valor debe ser asignado en el momento de la declaración
        }
    }
}