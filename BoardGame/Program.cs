
using BoardGame.Logic;
using BoardGame.Services;

SaveService saveService = new SaveService();

Console.WriteLine("================================");
Console.WriteLine("          ИГРА-ХОДИЛКА");
Console.WriteLine("================================");

Console.WriteLine("1 - Новая игра");
Console.WriteLine("2 - Загрузить сохранение");
Console.WriteLine("Q - Выход");

Console.Write("\nВыберите действие: ");
string command = Console.ReadLine() ?? "";

Game game;

if (command == "1")
{
    game = new Game("Данил", "Алексей");
}
else if (command == "2")
{
    var save = saveService.Load();

    if (save == null)
    {
        Console.WriteLine("Сохранение не найдено!");
        return;
    }

    game = new Game(save);
    Console.WriteLine("Игра успешно загружена!");
}
else
{
    Console.WriteLine("Выход из игры.");
    return;
}

while (game.Winner is null)
{
    game.MakeTurn();

    saveService.Save(game.CreateSave());

    if (game.Winner is not null)
        break;

    Console.WriteLine("\nНажмите Enter для следующего хода.");
    Console.WriteLine("Для выхода нажмите Q.");

    string nextCommand = Console.ReadLine() ?? "";

    if (nextCommand.Equals("q", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Игра сохранена!");
        break;
    }
}
