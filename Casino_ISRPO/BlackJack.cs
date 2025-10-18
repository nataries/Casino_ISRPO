using System.Windows.Markup;

class BlackJack : Game {
    Random random = new Random();
    private string[] suits = ["пик", "червей", "бубен", "треф"];
    private string[] rangs = ["2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A"];
    public override bool Play(Player player)

    {
        Console.WriteLine("Добро пожаловать в Блэкджек!");
        Console.Write("Введите размер ставки: ");
        int sum = int.Parse(Console.ReadLine());
        if (player.GetBalance() < sum || sum <=0) {
            Console.WriteLine("Недостаточно баланса для такой ставки");
            return false ;
        }

        string card1 = GetRandomCard();
        string card2 = GetRandomCard();
        string card3 = GetRandomCard();
        string card4 = GetRandomCard();

        Console.WriteLine($"Твои карты: {card1}, {card2}");
        Console.WriteLine($"Карты соперника: {card3}, {card4}");

        string rang1 = card1.Split(' ')[0];
        string rang2 = card2.Split(' ')[0];
        string rang3 = card3.Split(' ')[0];
        string rang4 = card4.Split(' ')[0];


        int playerTotal = GetCardValue(rang1) + GetCardValue(rang2);
        int compTotal = GetCardValue(rang3) + GetCardValue(rang4);

        Console.WriteLine($"Ваши очки: {playerTotal}");
        Console.WriteLine($"Очки соперника: {compTotal}");

        if (playerTotal > 21) {
            player.SubBalance(sum);
            Console.WriteLine("Перебор с очками, вы проиграли!");
        } else if (compTotal > 21 || playerTotal > compTotal) {
            player.AddBalance(sum);
            Console.WriteLine($"Вы выиграли, текущий баланс: {player.GetBalance()}");
        }
        else if (playerTotal < compTotal)
        {
            player.SubBalance(sum);
            Console.WriteLine($"Вы проиграли, текущий баланс: {player.GetBalance()}");
        }
        else
        {
            Console.WriteLine($"Ничья, текущий баланс: {player.GetBalance()}");
        }
        return true;
    }
    string GetRandomCard() {
        string sym1 = rangs[random.Next(rangs.Length)];
        string sym2 = suits[random.Next(suits.Length)];
        string card = sym1 + " " + sym2; 
        return card;
    }
    int GetCardValue(string sym1) {
        switch (sym1) {
            case "J":
                return 10; break;
            case "Q":
                return 10; break;
            case "K":
                return 10; break;
            case "A":
                return 11; break;
            default:
                return int.Parse(sym1); break;
        }

    }
}