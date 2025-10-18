abstract class Game {
    public string? Name { get; set; }
    public abstract bool Play(Player player);
}
