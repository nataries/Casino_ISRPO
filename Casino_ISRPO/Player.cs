class Player { 
public string Name { get; set; }
private int Balance = 1000;

    public Player(string name) {
        Name = string.IsNullOrWhiteSpace(name) ? "Игрок" : name;
    }
    public int AddBalance(int amount) {
        Balance += amount;
        return Balance;
    }
    public int SubBalance(int amount) {
        Balance -= amount;
        return Balance;
    }
    public int GetBalance()
    {
        return Balance;
    }

}
