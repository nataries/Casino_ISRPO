using System;
using System.Linq;
using System.Security.Cryptography;

class RussianRoulette: Game {
    Random random = new Random();
    int[] redNums = [1, 3, 5, 7, 9, 12, 14, 16, 18, 19, 21, 23, 25, 27, 30, 32, 34, 36];
    public override bool Play(Player player)
    {
        Console.WriteLine("Добро пожаловать в русскую рулетку!");
        Console.WriteLine("Выберите тип ставки(введите число): ");
        Console.WriteLine("1. По цвету (Red / Black)");
        Console.WriteLine("2. Чётное или нечётное число");
        Console.WriteLine("3. Конкретное число (0 - 36)");
        Console.Write("Введите ваш выбор: ");
        string choice = Console.ReadLine();

        Console.Write("Введите ставку: ");
        int money = int.Parse(Console.ReadLine());
        if (player.GetBalance() < money) {
            Console.WriteLine("Баланса не хватает"); return false;
        }

        int number = random.Next(0, 37);
        string color = GetColor(number);

        switch (choice) {
            case "1":
                Console.Write(" Введите цвет: (Red / Black)");
                string? playerColor = Console.ReadLine();
                if (color == playerColor)
                {
                    int result = player.AddBalance(money);
                    Console.WriteLine($"Ваша ставка выиграла, текущий баланс: {result}");
                }
                else {
                    int result = player.SubBalance(money);
                    Console.WriteLine($"Ваша ставка проиграла, текущий баланс: {result}");
                } break;
            case "2":
                Console.Write("Введите четное или нечетное (Even / Odd): ");
                string? yourChoice = Console.ReadLine();
                if (number == 0) {
                    int result = player.SubBalance(money);
                    Console.WriteLine($"Выпал 0, вы проиграли, текущий баланс: {result}");
                } else
                {
                    string typeNum = number % 2 == 0 ? "Even" : "Odd";
                    if (yourChoice == typeNum)
                    {
                        int result = player.AddBalance(money);
                        Console.WriteLine($"Ваша ставка выиграла, текущий баланс: {result}");
                    }
                    else
                    {
                        int result = player.SubBalance(money);
                        Console.WriteLine($"Ваша ставка проиграла, текущий баланс: {result}");
                    }
                } break;
            case "3":
                Console.Write("Введите ваше число (0-36): ");
                int playNum = int.Parse(Console.ReadLine());
                if (playNum == number) {
                    int result = player.AddBalance(money * 36);
                    Console.WriteLine($"Ваша ставка выиграла, текущий баланс: {result}");
                }
                else
                {
                    int result = player.SubBalance(money);
                    Console.WriteLine($"Ваша ставка проиграла, текущий баланс: {result}");
                } break;
            default: {
                    Console.WriteLine("Такой ставки нет");
                } break;
        }
        return true;
    }
    private string GetColor(int number) {
        if (number == 0) return "Green";
        return redNums.Contains(number) ? "Red" : "Black";
    }
}