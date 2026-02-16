using System;

class retoDatos
{    static void Main()
        
    {   Console.WriteLine();
        retoDatos.ejecutar();
        Console.WriteLine();
        retoOperadores.ejecutar();
    }

    public static void ejecutar()
    {
        // 1. Variable entera
        int age = 25;

        // 2. Variable decimal
        double height = 1.75;

        // 3. Variable booleana
        bool is_student = true;

        // 4. Variable de texto
        string name = "Ana";

        // 5. Variable de tipo carácter
        char grade = 'A';

        // Imprimir las variables
        Console.WriteLine("La edad es: " + age);
        Console.WriteLine("La estatura es: " + height);
        Console.WriteLine("¿Es estudiante?: " + (is_student ? "si" : "no"));
        Console.WriteLine("El nombre es: " + name);
        Console.WriteLine("La calificación es: " + grade);
    } }