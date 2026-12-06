using System.Text;

namespace HotelBooking;

internal static partial class Program
{
    private const string DataFile = "hotel_data.json";   // файл с данными лежит рядом с программой

    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        // Загружаем данные и создаём сервис. Второй параметр — «что делать для сохранения».
        var data = JsonStorage.Load(DataFile);
        var service = new HotelService(data, () => JsonStorage.Save(DataFile, data));

        Console.WriteLine("=== Система бронирования гостиничных номеров ===");

        // При первом запуске предлагаем заполнить базу примерами.
        if (service.Rooms.Count == 0 &&
            ConsoleUi.ReadYesNo("База пуста. Добавить демонстрационные данные?", true))
        {
            service.SeedDemo();
            Console.WriteLine("Демонстрационные данные добавлены.");
        }

        Menu("ГЛАВНОЕ МЕНЮ", "Выход",
            new[] { "Номера", "Клиенты", "Бронирования" },
            choice =>
            {
                switch (choice)
                {
                    case 1: RoomsMenu(service); break;
                    case 2: ClientsMenu(service); break;
                    case 3: BookingsMenu(service); break;
                }
            });

        Console.WriteLine("До свидания!");
    }

    /// <summary>
    /// Универсальное меню: печатает пункты, читает выбор, вызывает обработчик.
    /// HotelException (ошибка правил, например «номер занят») показывается пользователю,
    /// и программа продолжает работу, а не падает.
    /// </summary>
    private static void Menu(string title, string backText, string[] items, Action<int> handler)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"=== {title} ===");
            for (var i = 0; i < items.Length; i++)
                Console.WriteLine($"{i + 1}. {items[i]}");
            Console.WriteLine($"0. {backText}");

            var choice = ConsoleUi.ReadInt("Выберите пункт", 0, items.Length);
            if (choice == 0) return;    // выход из этого меню

            try
            {
                handler(choice);
            }
            catch (HotelException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
