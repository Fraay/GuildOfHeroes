public class GameSale
{
    public int Id { get; private set; }
    public Game? TargetGame { get; private set; }
    public bool IsCompleted { get; private set; }

    public GameSale(int id)
    {
        Id = id;
        TargetGame = null;
        IsCompleted = false;
    }

    public bool TryStart(Game game)
    {
        if (IsCompleted) return false;
        if (TargetGame != null) return false;
        if (!game.IsAvailaible()) return false;

        TargetGame = game;
        return true;
    }

    public bool TryFinish()
    {
        if (IsCompleted) return false;
        if (TargetGame == null) return false;

        if (TargetGame.RemoveQuantity(1))
        {
            IsCompleted = true;
            return true;
        }
        return false;
    }
}