namespace Casino_ISRPO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в казино!");
            Console.Write("Введите ваше имя: ");
            string? playerName = Console.ReadLine();

            Player player = new Player(playerName);

            bool playing = true;

            while (playing) {
                Console.WriteLine();
                Console.WriteLine($"{player.Name}, выберите игру, в которую хотите сыграть сегодня(напишите порядковый номер игры): ");
                Console.WriteLine("1. Русская рулетка");
                Console.WriteLine("2. Блэкджек");
                Console.WriteLine("0. Выйти из казино");
                Console.Write("Ваш выбор: ");
                string? answer = Console.ReadLine();

                Game? game = null;
                switch (answer) {
                    case "0":
                        playing = false;
                        Console.WriteLine("Вы вышли из казино");
                        continue;
                    case "1":
                        game = new RussianRoulette(); break;
                    case "2":
                        game = new BlackJack(); break;
                    default:
                        Console.WriteLine("Такой игры нет"); ; break;
                }

                bool success = game.Play(player);
                if (!success) {
                    Console.WriteLine("Ставка недопустима, казино для вас закрыто");break;
                }
                }
            }
        }
    }
}
