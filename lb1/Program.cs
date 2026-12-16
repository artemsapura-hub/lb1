using System;

class Program
{
    static void Main()
    {
        double a = ReadSide("a");
        double b = ReadSide("b");
        double c = ReadSide("c");

        if (!ArePositive(a, b, c))
        {
            Console.WriteLine("Сторони мають бути додатними числами.");
            return;
        }

        if (!CanFormTriangle(a, b, c))
        {
            Console.WriteLine("Трикутник з такими сторонами не існує.");
            return;
        }

        double perimeter = GetPerimeter(a, b, c);
        double area = GetArea(a, b, c);
        string type = GetTriangleType(a, b, c);

        ShowResult(perimeter, area, type);
    }

    static double ReadSide(string name)
    {
        Console.Write($"Введіть сторону {name}: ");
        return double.Parse(Console.ReadLine().Replace('.', ','));
    }

    static bool ArePositive(double a, double b, double c)
    {
        return a > 0 && b > 0 && c > 0;
    }

    static bool CanFormTriangle(double a, double b, double c)
    {
        return a + b > c && a + c > b && b + c > a;
    }

    static double GetPerimeter(double a, double b, double c)
    {
        return a + b + c;
    }

    static double GetArea(double a, double b, double c)
    {
        double p = GetPerimeter(a, b, c) / 2;
        return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
    }

    static string GetTriangleType(double a, double b, double c)
    {
        if (a == b && b == c)
            return "рівносторонній";

        if (a * a + b * b == c * c || a * a + c * c == b * b || b * b + c * c == a * a)
            return "прямокутний";

        if (a == b || a == c || b == c)
            return "рівнобедрений";

        return "довільний";
    }

    static void ShowResult(double perimeter, double area, string type)
    {
        Console.WriteLine($"Периметр: {perimeter}");
        Console.WriteLine($"Площа: {area:F2}");
        Console.WriteLine($"Вид трикутника: {type}");
    }
}