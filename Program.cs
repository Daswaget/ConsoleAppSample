using ConsoleAppSample.Games;

namespace ConsoleAppSample;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Добро пожаловать!");

        Console.WriteLine("Введите число");
        string input = Console.ReadLine()!;

        if (input is null || input.Length == 0)
        {
            Console.WriteLine("Вы не ввели текст!");
        }
        else if (int.TryParse(input, out int number))
        {
            Console.WriteLine($"Вы ввели число: {number}");
        }
        else if (input.Trim().Length == 0)
        {
            Console.WriteLine($"Вы ввели пытались ввести текст, но, к сожалению, вы этого не осилили!");
        }
        else if (input.Length == 1)
        {
            Console.WriteLine($"Вы ввели символ: {input}");
        }
        else
        {
            Console.WriteLine($"Вы ввели текст: {input}");
        }
    }
}
