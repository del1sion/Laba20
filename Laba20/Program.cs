using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.Write("Введите сторону a: ");
            double a = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону b: ");
            double b = double.Parse(Console.ReadLine());

            Console.Write("Введите сторону c: ");
            double c = double.Parse(Console.ReadLine());

            double p = Perimeter(a, b, c);

            Console.WriteLine("Периметр треугольника = " + p);
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: введено не число");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
    }

    static double Perimeter(double a, double b, double c)
    {
        if (a <= 0 || b <= 0 || c <= 0)
            throw new Exception("Стороны должны быть больше 0");

        return a + b + c;
    }
}