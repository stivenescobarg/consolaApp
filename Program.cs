using System;
using System.Linq;

namespace ConsolaApp
{
    class Program
    {
        private static int[] arregloActual = Array.Empty<int>();
        
        static void Main(string[] args)
        {
            Console.WriteLine("=== BIENVENIDO A CONSOLAAPP ===");
            MostrarMenuPrincipal();
        }

        static void MostrarMenuPrincipal()
        {
            while (true)
            {
                Console.WriteLine("\n=== MENÚ PRINCIPAL ===");
                Console.WriteLine("1. Operaciones con enteros");
                Console.WriteLine("2. Operaciones con strings");
                Console.WriteLine("3. Operaciones con arreglos");
                Console.WriteLine("4. Salir del programa");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                switch (opcion)
                {
                    case "1":
                        MenuEnteros();
                        break;
                    case "2":
                        MenuStrings();
                        break;
                    case "3":
                        MenuArreglos();
                        break;
                    case "4":
                        Console.WriteLine("Saliendo del programa, Hasta pronto.");
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione 1-4.");
                        break;
                }
            }
        }

        static void MenuEnteros()
        {
            while (true)
            {
                Console.WriteLine("\n=== OPERACIONES CON ENTEROS ===");
                Console.WriteLine("1. Sumar");
                Console.WriteLine("2. Restar");
                Console.WriteLine("3. Multiplicar");
                Console.WriteLine("4. Dividir");
                Console.WriteLine("5. Potencia");
                Console.WriteLine("6. Volver al menú principal");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                if (opcion == "6") break;

               
                if (EsOpcionValida(opcion, 1, 5))
                {
                    int opcionNum = int.Parse(opcion); // Ya sabemos que es válida
                    ProcesarOperacionEnteros(opcionNum);
                }
                else
                {
                    Console.WriteLine("Opción no válida. Por favor, seleccione 1-6.");
                }
            }
        }

       
        static bool EsOpcionValida(string opcion, int min, int max)
        {
            // Primero verificamos si es un número
            if (!int.TryParse(opcion, out int numero))
                return false;
            
            // Luego verificamos si está en el rango correcto
            return numero >= min && numero <= max;
        }

        static void ProcesarOperacionEnteros(int operacion)
        {
            try
            {
                Console.Write("Ingrese el primer número: ");
                string input1 = Console.ReadLine() ?? "";
                
                Console.Write("Ingrese el segundo número: ");
                string input2 = Console.ReadLine() ?? "";

                if (!EsNumeroValido(input1) || !EsNumeroValido(input2))
                {
                    Console.WriteLine("Error: Debe ingresar números enteros válidos.");
                    return;
                }

                int num1 = int.Parse(input1);
                int num2 = int.Parse(input2);

                int resultado = 0;
                string operador = "";

                switch (operacion)
                {
                    case 1: // Sumar
                        resultado = num1 + num2;
                        operador = "+";
                        break;
                    case 2: // Restar
                        resultado = num1 - num2;
                        operador = "-";
                        break;
                    case 3: // Multiplicar
                        resultado = num1 * num2;
                        operador = "*";
                        break;
                    case 4: // Dividir
                        if (num2 == 0)
                        {
                            Console.WriteLine("Error: No se puede dividir por cero.");
                            return;
                        }
                        resultado = num1 / num2;
                        operador = "/";
                        break;
                    case 5: // Potencia
                        resultado = (int)Math.Pow(num1, num2);
                        operador = "^";
                        break;
                }

                Console.WriteLine($"Resultado: {num1} {operador} {num2} = {resultado}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error inesperado: {ex.Message}");
            }
        }

        // NUEVO MÉTODO PARA VALIDAR NÚMEROS - más simple
        static bool EsNumeroValido(string input)
        {
            return int.TryParse(input, out _);
        }

        // El resto del código se mantiene igual...
        static void MenuStrings()
        {
            while (true)
            {
                Console.WriteLine("\n=== OPERACIONES CON STRINGS ===");
                Console.WriteLine("1. Concatenar dos cadenas");
                Console.WriteLine("2. Buscar palabra/carácter");
                Console.WriteLine("3. Aplicar formato");
                Console.WriteLine("4. Volver al menú principal");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                if (opcion == "4") break;

                switch (opcion)
                {
                    case "1":
                        ConcatenarCadenas();
                        break;
                    case "2":
                        BuscarEnCadena();
                        break;
                    case "3":
                        AplicarFormato();
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, seleccione 1-4.");
                        break;
                }
            }
        }

        static void ConcatenarCadenas()
        {
            Console.Write("Ingrese la primera cadena: ");
            string cadena1 = Console.ReadLine() ?? "";
            
            Console.Write("Ingrese la segunda cadena: ");
            string cadena2 = Console.ReadLine() ?? "";

            string resultado = cadena1 + cadena2;
            Console.WriteLine($"Cadena concatenada: {resultado}");
        }

        static void BuscarEnCadena()
        {
            Console.Write("Ingrese la cadena principal: ");
            string cadenaPrincipal = Console.ReadLine() ?? "";
            
            Console.Write("Ingrese lo que desea buscar: ");
            string busqueda = Console.ReadLine() ?? "";

            if (string.IsNullOrEmpty(cadenaPrincipal) || string.IsNullOrEmpty(busqueda))
            {
                Console.WriteLine("Error: Ambas cadenas deben tener contenido.");
                return;
            }

            bool encontrado = cadenaPrincipal.Contains(busqueda);
            int posicion = cadenaPrincipal.IndexOf(busqueda);

            if (encontrado)
            {
                Console.WriteLine($"¡Encontrado! La búsqueda '{busqueda}' aparece en la posición {posicion}.");
            }
            else
            {
                Console.WriteLine($"No se encontró '{busqueda}' en la cadena.");
            }
        }

        static void AplicarFormato()
        {
            Console.Write("Ingrese la cadena a formatear: ");
            string cadena = Console.ReadLine() ?? "";

            Console.WriteLine("\nOpciones de formato:");
            Console.WriteLine("1. Convertir a MAYÚSCULAS");
            Console.WriteLine("2. Convertir a minúsculas");
            Console.WriteLine("3. Eliminar espacios en blanco");
            Console.Write("Seleccione formato: ");

            string opcion = Console.ReadLine() ?? "";
            string resultado = cadena;

            switch (opcion)
            {
                case "1":
                    resultado = cadena.ToUpper();
                    Console.WriteLine($"Resultado: {resultado}");
                    break;
                case "2":
                    resultado = cadena.ToLower();
                    Console.WriteLine($"Resultado: {resultado}");
                    break;
                case "3":
                    resultado = cadena.Replace(" ", "");
                    Console.WriteLine($"Resultado: {resultado}");
                    break;
                default:
                    Console.WriteLine("Opción de formato no válida.");
                    break;
            }
        }

        static void MenuArreglos()
        {
            while (true)
            {
                Console.WriteLine("\n=== OPERACIONES CON ARREGLOS ===");
                Console.WriteLine("1. Crear un arreglo");
                Console.WriteLine("2. Ordenar el arreglo");
                Console.WriteLine("3. Buscar un elemento");
                Console.WriteLine("4. Mostrar el arreglo actual");
                Console.WriteLine("5. Volver al menú principal");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine() ?? "";

                if (opcion == "5") break;

                // VERSIÓN SIMPLIFICADA - usando nuestro método
                if (EsOpcionValida(opcion, 1, 4))
                {
                    int opcionNum = int.Parse(opcion);
                    
                    switch (opcionNum)
                    {
                        case 1:
                            CrearArreglo();
                            break;
                        case 2:
                            OrdenarArreglo();
                            break;
                        case 3:
                            BuscarEnArreglo();
                            break;
                        case 4:
                            MostrarArreglo();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida. Por favor, seleccione 1-5.");
                }
            }
        }

        static void CrearArreglo()
        {
            try
            {
                Console.Write("Ingrese el tamaño del arreglo: ");
                string input = Console.ReadLine() ?? "";
                
                if (!EsNumeroValido(input))
                {
                    Console.WriteLine("Error: Debe ingresar un número entero válido.");
                    return;
                }

                int tamaño = int.Parse(input);
                
                if (tamaño <= 0)
                {
                    Console.WriteLine("Error: El tamaño debe ser un número positivo.");
                    return;
                }

                arregloActual = new int[tamaño];

                for (int i = 0; i < tamaño; i++)
                {
                    Console.Write($"Ingrese el valor para la posición {i}: ");
                    string valorInput = Console.ReadLine() ?? "";
                    
                    if (!EsNumeroValido(valorInput))
                    {
                        Console.WriteLine("Error: Debe ingresar un número entero válido.");
                        i--; // Repetir esta posición
                        continue;
                    }
                    
                    arregloActual[i] = int.Parse(valorInput);
                }

                Console.WriteLine("Arreglo creado exitosamente.");
                MostrarArreglo();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear el arreglo: {ex.Message}");
            }
        }

        static void OrdenarArreglo()
        {
            if (arregloActual.Length == 0)
            {
                Console.WriteLine("Error: No hay arreglo creado. Primero cree un arreglo.");
                return;
            }

            Array.Sort(arregloActual);
            Console.WriteLine("Arreglo ordenado exitosamente.");
            MostrarArreglo();
        }

        static void BuscarEnArreglo()
        {
            if (arregloActual.Length == 0)
            {
                Console.WriteLine("Error: No hay arreglo creado. Primero cree un arreglo.");
                return;
            }

            Console.Write("Ingrese el número a buscar: ");
            string input = Console.ReadLine() ?? "";
            
            if (!EsNumeroValido(input))
            {
                Console.WriteLine("Error: Debe ingresar un número entero válido.");
                return;
            }

            int busqueda = int.Parse(input);
            int posicion = Array.IndexOf(arregloActual, busqueda);

            if (posicion != -1)
            {
                Console.WriteLine($"Encontrado, El número {busqueda} está en la posición {posicion}.");
            }
            else
            {
                Console.WriteLine($"El número {busqueda} no se encuentra en el arreglo.");
            }
        }

        static void MostrarArreglo()
        {
            if (arregloActual.Length == 0)
            {
                Console.WriteLine("El arreglo está vacío. Primero cree un arreglo.");
                return;
            }

            Console.WriteLine("Arreglo actual: [" + string.Join(", ", arregloActual) + "]");
        }
    }
}