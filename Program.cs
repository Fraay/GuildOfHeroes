// // Probe.Run();

// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);
// Hero alexander = new Hero("   Александр   ", 150);
// Hero sergey = new Hero("Сергей", 110);

// alexander.TakeDamage(10);
// alexander.Heal(10);

// Guild guild = new Guild("Гильдия героев");
// guild.AddHero(yaroslav);
// guild.AddHero(anastasia);
// guild.AddHero(artem);
// guild.AddHero(alexander);
// guild.AddHero(sergey);

// Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
// Console.WriteLine();

// QuestBoard board = new QuestBoard(guild);

// Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
// Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
// Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");

// Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
// Hero? assigned = floatQuest.AssignedHero;
// if (assigned != null) {
//     Console.WriteLine($"Исполнитель: {assigned.Name}");
// }
// Console.WriteLine($"Опыт после назначения: {sergey.Experience}");

// Console.WriteLine($"Завершение: {board.TryComplete(101)}");
// Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
// Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
// Console.WriteLine($"Опыт после повтора: {sergey.Experience}");

// Console.WriteLine();
// Console.WriteLine(floatQuest.GetInfo());
// Console.WriteLine(sergey.GetInfo());