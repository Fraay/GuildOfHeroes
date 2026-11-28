Game Minecraft = new Game("   Майнкрафт   ", "Песочница с открытым миром", 2009);
Game GTAVI = new Game("ГТА 6", "Экшен и шутер от третьего лица", 2026);
Game HalfLife2 = new Game("Халф-Лайф 2", "Шутер от первого лица", 2004);

Game invalidGame = new Game("   ", "Жанр", 2000);
Console.WriteLine($"Имя Minecraft после очистки: [{Minecraft.Name}]");
Console.WriteLine($"Имя invalidGame: [{invalidGame.Name}]");
Console.WriteLine();

Console.WriteLine("Состояние до действий:");
Console.WriteLine(Minecraft.GetInfo());
Console.WriteLine();

Minecraft.AddQuantity(35);
GTAVI.AddQuantity(10);
HalfLife2.AddQuantity(26);
Minecraft.NewRating(5.5); // Исправлено: добавлена точка с запятой
Minecraft.NewRating(2.0);

Minecraft.NewRating(-1.0);
Minecraft.AddQuantity(-5);

Console.WriteLine("Состояние после действий:");
Console.WriteLine(Minecraft.GetInfo());
Console.WriteLine();
Console.WriteLine(GTAVI.GetInfo());
Console.WriteLine();
Console.WriteLine(HalfLife2.GetInfo());