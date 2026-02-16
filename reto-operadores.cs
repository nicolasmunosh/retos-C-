using System;

class retoOperadores
{
    public static void ejecutar()
    {
        int width = 7;
        int height = 5;

        int area = width * height;
        int perimeter = 2 * width + 2 * height;

        width += 3;
        height -= 2;

        area = width * height;
        perimeter = 2 * width + 2 * height;

        Console.WriteLine("ancho final: " + width);
        Console.WriteLine("altura final: " + height);
        Console.WriteLine("Área final: " + area);
        Console.WriteLine("Perímetro final: " + perimeter);
    }
}
