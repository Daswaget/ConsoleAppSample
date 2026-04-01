#pragma warning disable IDE0018 // Объявление встроенной переменной
#pragma warning disable IDE0180 // Использовать кортеж для переключения значений

namespace ConsoleAppSample.Games;

public class NumberGuessingGame(int range) : IGame
{
    private readonly int range = range;

    public bool Run(string text)
    {

        if (!int.TryParse(text, out int number))
        {
            PrintNotANumberText();
            return false;
        }

        int min = number - range, max = number + range;
        int target, input;

        if (range < 0)
        {
            int temp = min;
            min = max;
            max = temp;
        }

        if (Random.Shared.Next(0, 2) == 0)
        {
            target = Random.Shared.Next(min, number);
        }
        else
        {
            target = Random.Shared.Next(number, max) + 1;
        }

        Console.WriteLine($"Я загадал число от {min} до {max} и это точно не {number}.\nПопробуй угадать!");

        while (true)
        {
            if (!int.TryParse(Console.ReadLine(), out input))
            {
                PrintNotANumberText();
                return false;
            }

            if (input == target)
            {
                Console.WriteLine($"Вы угадали! Это было число: {target}.");
                return true;
            }

            if (input < min || input > max)
            {
                Console.WriteLine($"Вы вышли за пределы! Надеюсь хотя бы в туалете вы будете точнее. А число было: {target}.");
                return false;
            }

            Console.WriteLine("Вы не угадали. Попробуйте ещё раз!");
        }
    }

    private static void PrintNotANumberText()
    {
        Console.WriteLine($"Вы ввели не число! Вы проиграли!");
    }
}
