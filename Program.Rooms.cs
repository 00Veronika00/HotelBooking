namespace HotelBooking;

// Часть Program: меню «Номера».
internal static partial class Program
{
    private static void RoomsMenu(HotelService s) =>
        Menu("НОМЕРА", "Назад",
            new[] { "Список номеров", "Добавить номер", "Редактировать номер", "Удалить номер" },
            choice =>
            {
                switch (choice)
                {
                    case 1: ShowRooms(s); ConsoleUi.Pause(); break;
                    case 2: AddRoom(s); break;
                    case 3: EditRoom(s); break;
                    case 4: DeleteRoom(s); break;
                }
            });

    /// <summary>Печатает таблицу всех номеров.</summary>
    private static void ShowRooms(HotelService s)
    {
        var rows = s.Rooms.Select(r => new[]
        {
            r.Id.ToString(), r.Number, r.Type.Name(), r.Capacity.ToString(),
            ConsoleUi.Money(r.PricePerNight), r.IsActive ? "Доступен" : "Недоступен",
            ConsoleUi.Truncate(r.Description, 30)
        }).ToList();
        ConsoleUi.PrintTable(new[] { "ID", "Номер", "Тип", "Мест", "Цена за ночь", "Статус", "Описание" }, rows);
    }

    private static void AddRoom(HotelService s)
    {
        Console.WriteLine("\n--- Новый номер ---");
        var number = ConsoleUi.ReadString("Номер комнаты");
        var type = ConsoleUi.ReadRoomType("Тип номера");
        var capacity = ConsoleUi.ReadInt("Вместимость (чел.)", 1, 20);
        var price = ConsoleUi.ReadDecimal("Цена за ночь, руб.");
        var description = ConsoleUi.ReadString("Описание (необязательно)", null, required: false);

        var room = s.AddRoom(number, type, capacity, price, description);
        Console.WriteLine($"Номер {room.Number} добавлен (ID {room.Id}).");
    }

    private static void EditRoom(HotelService s)
    {
        ShowRooms(s);
        var id = ConsoleUi.ReadInt("ID номера для редактирования (0 — отмена)", 0, int.MaxValue);
        if (id == 0) return;
        var room = s.GetRoom(id) ?? throw new HotelException("Номер не найден");

        // В квадратных скобках показывается текущее значение; Enter оставляет его без изменений.
        Console.WriteLine("\nEnter — оставить текущее значение, «-» — очистить описание.");
        var number = ConsoleUi.ReadString("Номер комнаты", room.Number);
        var type = ConsoleUi.ReadRoomType("Тип номера", room.Type);
        var capacity = ConsoleUi.ReadInt("Вместимость (чел.)", 1, 20, room.Capacity);
        var price = ConsoleUi.ReadDecimal("Цена за ночь", room.PricePerNight);
        var description = ConsoleUi.ReadString("Описание", room.Description, required: false);
        var active = ConsoleUi.ReadYesNo("Доступен для бронирования?", room.IsActive);

        s.UpdateRoom(id, number, type, capacity, price, description, active);
        Console.WriteLine("Данные номера обновлены.");
    }

    private static void DeleteRoom(HotelService s)
    {
        ShowRooms(s);
        var id = ConsoleUi.ReadInt("ID номера для удаления (0 — отмена)", 0, int.MaxValue);
        if (id == 0) return;
        var room = s.GetRoom(id) ?? throw new HotelException("Номер не найден");

        if (!ConsoleUi.ReadYesNo($"Удалить номер {room.Number}?", false)) return;

        s.DeleteRoom(id);   // если есть бронирования — бросит HotelException, её покажет Menu
        Console.WriteLine("Номер удалён.");
    }
}
