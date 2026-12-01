public class GameSale
{
    public int Id { get; private set; }
    public Game? TargetGame { get; private set; }
    public SaleStatus Status { get; private set; }

    public GameSale(int id)
    {
        Id = id;
        TargetGame = null;
        Status = SaleStatus.Open;
    }

    public bool TryStart(Game game)
    {
        if (Status != SaleStatus.Open) return false;
        if (!game.IsAvailaible()) return false;

        TargetGame = game;
        Status = SaleStatus.Active;
        return true;
    }

    public bool TryFinish()
    {
        if (Status != SaleStatus.Active) return false;
        if (TargetGame == null) return false;

        if (TargetGame.RemoveQuantity(1))
        {
            Status = SaleStatus.Completed;
            return true;
        }
        return false;
    }

    public bool TryCancel()
    {
        if (Status != SaleStatus.Open && Status != SaleStatus.Active) return false;

        Status = SaleStatus.Cancelled;
        return true;
    }
}