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

            /*                    ┏━━━✦❘༻༺❘✦━━━┓
                                * ┃  ESTRUCTURA ┃
                                * ┗━━━✦❘༻༺❘✦━━━┛*/


            var myArray = new string[] { "Manzana", "Banana", "Cereza" };// declara un array de cadenas llamado myArray
            Console.WriteLine(myArray.Length);// imprime la longitud del array (3)
            Console.WriteLine(string.Join(", ", myArray));
            Console.WriteLine(myArray[0]);// imprime el primer elemento del array (Manzana)

            myArray[2] = "Naranja";// cambia el tercer elemento del array a Naranja
            Console.WriteLine(myArray[2]);// imprime el tercer elemento del array (Naranja


            var myDictionary = new Dictionary<string, int>// declara un diccionario llamado myDictionary
            {
                {"Uno", 1 },
                {"Dos", 2 },
                {"Tres", 3 }
            };

            Console.WriteLine(myDictionary["Dos"]);// imprime el valor asociado a la clave "Dos" (2)
            myDictionary["Tres"] = 33;// cambia el valor asociado a la clave "Tres" a 33
            Console.WriteLine(myDictionary["Tres"]);// imprime el valor asociado a la clave "Tres

            var mySet = new HashSet<string> { "Cero", "Dos", "Teres", "Dos" };// declara un conjunto llamado mySet
            //HshSet no permite elementos duplicados
            Console.WriteLine(mySet.Count);// imprime la cantidad de elementos en el conjunto (3)

            var myTuple = (Nombre: "Juan", Edad: 30, Ciudad: "Madrid");// declara una tupla llamada myTuple
            var tuble2 = ("Manzana", "pedrito", "juanito");// declara una tupla sin nombres de elementos

            Console.WriteLine(tuble2);// imprime la tupla completa
            Console.WriteLine(myTuple);// imprime la tupla completa

            /*                    ┏━━━✦❘༻༺❘✦━━━┓
                                * ┃    BUCLES   ┃
                                * ┗━━━✦❘༻༺❘✦━━━┛*/

            for (int i = 0; i < 10; i++)// bucle for que recorre el array myArray
            {
                Console.WriteLine(i);// imprime el valor de i en cada iteración
            }

            foreach (var myItem in myArray)// bucle foreach que recorre el array myArray
            {
                Console.WriteLine(myItem);// imprime el valor de fruta en cada iteración
            }

            foreach (var myItem in myDictionary)// bucle foreach que recorre el diccionario myDictionary
            {
                Console.WriteLine(myItem);// imprime el par clave-valor en cada iteración
            }

            foreach (var myItem in mySet)// bucle foreach que recorre el conjunto mySet
            {
                Console.WriteLine(myItem);// imprime el valor de myItem en cada iteración
            }
            
            /*                    ┏━━━✦❘༻༺❘✦━━━┓
                                * ┃   Flujos    ┃
                                * ┗━━━✦❘༻༺❘✦━━━┛*/

            int myInt = 10;// declara una variable entera llamada myInt y le asigna el valor 10
            bool myBool = true;// declara una variable booleana llamada myBool y le asigna el valor true
            if (myInt == 11 && myBool == true)//la estructura if evalua si my Int es igual a 11
            {
                Console.WriteLine("El valor de myInt es 11");// si la condición es verdadera, imprime el valor de myInt
            }
            else if (myInt == 12 || myBool == false)
            {
                Console.WriteLine("El valor de myInt es 12");
            }
            else
            {
                Console.WriteLine("El valor de myInt no es 11");// si la condición es falsa, imprime el valor de myInt  
            }

            /*                    ┏━━━✦❘༻༺❘✦━━━┓
                                * ┃  FUNCIONES  ┃
                                * ┗━━━✦❘༻༺❘✦━━━┛*/
            
            MyFunction();// llama a la función MyFunction
            MyFunctionWithParameters("Hola desde los parámetros", 42);// llama a la función MyFunctionWithParameters con argumentos
            Console.WriteLine("El valor devuelto es: " + MyFunctionWithReturnValue(5, 10));// llama a la función MyFunctionWithReturnValue y imprime el valor devuelto
        
        
        /*                    ┏━━━✦❘༻༺❘✦━━━┓
                            * ┃   CLASES    ┃
                            * ┗━━━✦❘༻༺❘✦━━━┛*/

            var myclass = new MyClass("Wilmer");// crea una instancia de la clase MyClass
            myclass.myName = "Wilmer Quim";// asigna un valor al atributo myName de la instancia myclass
            Console.WriteLine(myclass.myName);
        }



        // definición de una función llamada MyFunction
        static void MyFunction()// las funciones se definen fuera del Main
        {
        Console.WriteLine("Esta es una función de ejemplo");
        }
        // definición de una función llamada MyFunctionWithParameters que recibe dos parámetros
        static void MyFunctionWithParameters(string mensaje, int numero)// las funciones se definen fuera del Main
        {
            Console.WriteLine("Mensaje: " + mensaje + ", Número: " + numero);
        }
        // definición de una función llamada MyFunctionWithReturnValue que recibe dos parámetros y devuelve un valor entero
        static int MyFunctionWithReturnValue(int a, int b)
        {
            return a + b;// devuelve la suma de a y b
        }
        


        class MyClass// definicion de una clase llama da MyClass, class sirve para crear objetos, por ejemplo un coche, una persona, etc.
        {
            public string myName {get; set; }// atributo de la clase MyClass
        
            public MyClass(string myCurrentName )// constructor de la clase MyClass
            {
                myName = myCurrentName;// asigna un valor al atributo nombre
            }
        }
    }    
}