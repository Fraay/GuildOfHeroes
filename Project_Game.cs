Game minecraft = new Game("   Майнкрафт   ", "Песочница с открытым миром", 2009);
Game gtavi = new Game("ГТА 6", "Экшен и шутер от третьего лица", 2026);
Game halflife2 = new Game("Халф-Лайф 2", "Шутер от первого лица", 2004);

Catalog myCatalog = new Catalog("Мой каталог игр");

Console.WriteLine($"Добавление Minecraft: {myCatalog.AddGame(minecraft)}");
Console.WriteLine($"Добавление GTA VI: {myCatalog.AddGame(gtavi)}");
Console.WriteLine($"Добавление Half-Life 2: {myCatalog.AddGame(halflife2)}");

Console.WriteLine($"Повторное добавление Minecraft: {myCatalog.AddGame(minecraft)}");

Console.WriteLine();
Console.WriteLine($">>> {myCatalog.Name} <<<");
Console.WriteLine($"Игр в каталоге: {myCatalog.GameCount}");

Game? found = myCatalog.FindGameByName("   майнкрафт ");
if (found != null) {
    Console.WriteLine($"Найден по запросу: {found.Name}");
} else {
    Console.WriteLine("Игра не найдена.");
}

Game? notFound = myCatalog.FindGameByName("Ведьмак 3");
if (notFound == null) {
    Console.WriteLine("Ведьмак 3 не найден в каталоге.");
}

Console.WriteLine($"Попытка удалить Ведьмака 3: {myCatalog.RemoveGame("Ведьмак 3")}");

minecraft.AddQuantity(35);
gtavi.AddQuantity(10);
Console.WriteLine($"Игр в наличии на складе: {myCatalog.CountAvailable()}");

List<Game> gamesCopy = myCatalog.GetGames();
gamesCopy.Clear();
Console.WriteLine($"В копии после Clear: {gamesCopy.Count}");
Console.WriteLine($"В каталоге после Clear копии: {myCatalog.GameCount}");