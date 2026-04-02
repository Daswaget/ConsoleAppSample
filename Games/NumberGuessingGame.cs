namespace ConsoleAppSample.Games;

public class NumberGuessingGame(int range, uint attempts) : IGame
{
    private readonly int range = range;
    private readonly uint attempts = attempts;

    public bool Run(string text)
    {
        if (!int.TryParse(text, out int number))
        {
            PrintNotANumberText();
            return false;
        }

        int range = this.range;

        if (range < 0) range = -range;

        int min = number - range;
        int max = number + range;

        if (min > number)
        {
            min = int.MinValue;
            max = int.MinValue + range * 2;
        }
        else if (max < number)
        {
            max = int.MaxValue;
            min = int.MaxValue - range * 2;
        }

        int target, currentAttempt = 0;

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
            if (!int.TryParse(Console.ReadLine(), out int input))
            {
                PrintNotANumberText();
                return false;
            }

            if (input == target)
            {
                Console.WriteLine($"Вы угадали! Это было число: {target}. Попыток использовано: {currentAttempt}.");
                return true;
            }

            if (input < min || input > max)
            {
                Console.WriteLine($"Вы вышли за пределы! Надеюсь хотя бы в туалете вы будете точнее. А число было: {target}.");
                return false;
            }

            currentAttempt++;
            if (currentAttempt + 1 == attempts)
            {
                Console.WriteLine("Вы не угадали. Осталась последняя попытка!");
            }
            else if (currentAttempt >= attempts)
            {
                Console.WriteLine("Вы проиграли. Попыток больше не осталось!");
                return false;
            }
            else
            {
                Console.WriteLine($"Вы не угадали. Попыток осталось: {attempts - currentAttempt}. Попробуйте ещё раз!");
            }
        }
    }

    private static void PrintNotANumberText()
    {
        Console.WriteLine($"Вы ввели не число! Вы проиграли!");
    }
}
