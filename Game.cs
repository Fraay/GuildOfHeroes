public class Game
{
    private string _name = "Безымянная игра";

    public string Name
    {
        get { return _name; }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                _name = "Безымянная игра";
                return;
            }
            _name = value.Trim();
        }
    }

    public string Genre { get; private set; }
    public int Year { get; private set; }
    public int Quantity { get; private set; }
    public double Rating { get; private set; }

    public Game(string name, string genre, int year)
    {
        Name = name;
        Genre = genre;
        Year = year;
        Quantity = 0;
        Rating = 0.0;
    }

    public void NewRating(double amount)
    {
        if (amount <= 0) return;
        if (Rating + amount > 5.0)
        {
            Rating = 5.0;
            return;
        }
        Rating += amount;
    }

    public void AddQuantity(int amount)
    {
        if (amount <= 0) return;
        if (amount > int.MaxValue - Quantity) return;
        Quantity += amount;
    }

    public bool RemoveQuantity(int amount)
    {
        if (amount <= 0) return false;
        if (Quantity < amount) return false;
        
        Quantity -= amount;
        return true;
    }

    public bool IsAvailaible()
    {
        return Quantity > 0;
    }

    public string GetInfo()
    {
        return $">>> {Name} <<<\n" +
               $"Жанр: {Genre}\n" +
               $"Год выпуска: {Year}\n" +
               $"Рейтинг: {Rating}\n" +
               $"Копий в наличии: {Quantity}";
    }
}