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
        int age = 25;

        double height = 1.75;

        bool is_student = true;

        string name = "Ana";

        char grade = 'A';

        Console.WriteLine("La edad es: " + age);
        Console.WriteLine("La estatura es: " + height);
        Console.WriteLine("¿Es estudiante?: " + (is_student ? "si" : "no"));
        Console.WriteLine("El nombre es: " + name);
        Console.WriteLine("La calificación es: " + grade);
    } }