Game minecraft = new Game("   Майнкрафт   ", "Песочница с открытым миром", 2009);
Game gtavi = new Game("ГТА 6", "Экшен и шутер от третьего лица", 2026);
Game halflife2 = new Game("Халф-Лайф 2", "Шутер от первого лица", 2004);

Catalog myCatalog = new Catalog("Мой каталог игр");
myCatalog.AddGame(minecraft);
myCatalog.AddGame(gtavi);
myCatalog.AddGame(halflife2);

minecraft.AddQuantity(35);
gtavi.AddQuantity(10);

Console.WriteLine("--- ПР №7: Состояния и занятость ---");
SalesBoard salesBoard = new SalesBoard(myCatalog);
salesBoard.AddSale(new GameSale(1));
salesBoard.AddSale(new GameSale(2));

Console.WriteLine($"Старт продажи Майнкрафта (№1): {salesBoard.TryStart(1, "Майнкрафт")}");
salesBoard.AddSale(new GameSale(3));
Console.WriteLine($"Старт второй продажи Майнкрафта (№3): {salesBoard.TryStart(3, "Майнкрафт")}");

Console.WriteLine($"Отмена продажи №1: {salesBoard.TryCancel(1)}");

Console.WriteLine($"Повторный старт продажи №3 после отмены: {salesBoard.TryStart(3, "Майнкрафт")}");

Console.WriteLine($"Завершение продажи №3: {salesBoard.TryFinish(3)}");
Console.WriteLine($"Копий Майнкрафта после продажи: {minecraft.Quantity}");