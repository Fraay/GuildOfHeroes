Game minecraft = new Game("   Майнкрафт   ", "Песочница с открытым миром", 2009);
Game gtavi = new Game("ГТА 6", "Экшен и шутер от третьего лица", 2026);
Game halflife2 = new Game("Халф-Лайф 2", "Шутер от первого лица", 2004);

Catalog myCatalog = new Catalog("Мой каталог игр");

myCatalog.Games.Add(minecraft);
myCatalog.Games.Add(gtavi);
myCatalog.Games.Add(halflife2);

Console.WriteLine($">>> {myCatalog.Name} <<<");
Console.WriteLine($"Игр в каталоге: {myCatalog.Games.Count}");

if (myCatalog.Games.Count > 0) {
    Console.WriteLine($"Первая игра: {myCatalog.Games[0].Name}");
    Console.WriteLine($"Последняя игра: {myCatalog.Games[myCatalog.Games.Count - 1].Name}");
}

Console.WriteLine();
foreach (Game game in myCatalog.Games) {
    Console.WriteLine(game.GetInfo());
    Console.WriteLine();
}

Game witcher3 = new Game("Ведьмак 3", "RPG", 2015);
myCatalog.Games.Add(witcher3);

minecraft.AddQuantity(35);
gtavi.AddQuantity(10);
halflife2.AddQuantity(26);

int availableCount = 0;
foreach (Game game in myCatalog.Games) {
    if (game.IsAvailaible()) {
        availableCount++;
    }
}
Console.WriteLine($"Игр в наличии на складе: {availableCount}");

gtavi.AddQuantity(5); 
Console.WriteLine("\nПосле добавления 5 копий ГТА 6:");
foreach (Game game in myCatalog.Games) {
    if (game.Name == "ГТА 6") {
        Console.WriteLine($"{game.Name}: копий - {game.Quantity}");
    }
}