using ConsoleAppSample.Games;

namespace ConsoleAppSample;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Добро пожаловать!");

        Console.WriteLine("Введите число");
        string? input = Console.ReadLine();

        IGame? game = null; 

        if (input == null)
        {
            Console.WriteLine("Вы не ввели текст!");
            return;
        }
        else if(int.TryParse(input, out int number))
        {
            Console.WriteLine($"Вы ввели число: {number}");
            game = new NumberGuessingGame(range: 5);
        }
        else if (input.Trim().Length == 0)
        {
            Console.WriteLine($"Вы пытались ввести текст, но, к сожалению, не осилили этого!");
        }
        else if (input.Length == 1)
        {
            Console.WriteLine($"Вы ввели символ: {input}");
        }
        else
        {
            Console.WriteLine($"Вы ввели текст: {input}");
        }

        if (game != null)
        {
            Console.WriteLine("Запускаю игру!");
            game.Run(input);
        }
    }
}
