namespace Homework4_hard
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите a:");
            int a = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите b:");
            int b = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите c:");
            int c = int.Parse(Console.ReadLine());

            Console.WriteLine("Введите d:");
            int d = int.Parse(Console.ReadLine());

            // Считаем по формуле с приведением к double для точного деления
            double result = (double)(a * b) / 2 + (double)(c * d) / 3;

            Console.WriteLine($"Результат выражения: {result}");
        }
    }
}
