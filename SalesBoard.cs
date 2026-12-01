public class SalesBoard
{
    private readonly Catalog _catalog;
    private readonly List<GameSale> _sales = new List<GameSale>();

    public SalesBoard(Catalog catalog)
    {
        _catalog = catalog;
    }

    public bool AddSale(GameSale sale)
    {
        if (sale.Status != SaleStatus.Open) return false;
        if (FindSale(sale.Id) != null) return false;
        _sales.Add(sale);
        return true;
    }

    public GameSale? FindSale(int id)
    {
        foreach (GameSale sale in _sales)
        {
            if (sale.Id == id) return sale;
        }
        return null;
    }
    public bool IsGameBusy(Game game)
    {
        foreach (GameSale sale in _sales)
        {
            if (sale.Status == SaleStatus.Active && sale.TargetGame == game)
            {
                return true;
            }
        }
        return false;
    }

    public bool TryStart(int saleId, string gameName)
    {
        GameSale? sale = FindSale(saleId);
        if (sale == null) return false;

        Game? game = _catalog.FindGameByName(gameName);
        if (game == null) return false;

        if (IsGameBusy(game)) return false;

        return sale.TryStart(game);
    }

    public bool TryFinish(int saleId)
    {
        GameSale? sale = FindSale(saleId);
        if (sale == null) return false;
        return sale.TryFinish();
    }

    public bool TryCancel(int saleId)
    {
        GameSale? sale = FindSale(saleId);
        if (sale == null) return false;
        return sale.TryCancel();
    }
}