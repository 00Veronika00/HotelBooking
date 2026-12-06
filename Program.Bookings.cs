namespace HotelBooking;

// Часть Program: меню «Бронирования».
internal static partial class Program
{
    private static void BookingsMenu(HotelService s) =>
        Menu("БРОНИРОВАНИЯ", "Назад",
            new[]
            {
                "Создать бронирование",
                "Проверить доступность номеров на даты",
                "Отменить бронирование",
                "Текущие бронирования",
                "Предстоящие бронирования",
                "Завершённые бронирования",
                "Отменённые бронирования",
                "Все бронирования"
            },
            choice =>
            {
                switch (choice)
                {
                    case 1: NewBooking(s); break;
                    case 2: CheckAvailability(s); ConsoleUi.Pause(); break;
                    case 3: CancelBooking(s); break;
                    case 4: ShowBookings(s, BookingState.Current); ConsoleUi.Pause(); break;
                    case 5: ShowBookings(s, BookingState.Upcoming); ConsoleUi.Pause(); break;
                    case 6: ShowBookings(s, BookingState.Completed); ConsoleUi.Pause(); break;
                    case 7: ShowBookings(s, BookingState.Cancelled); ConsoleUi.Pause(); break;
                    case 8: ShowBookings(s, null); ConsoleUi.Pause(); break;
                }
            });

    /// <summary>Печатает бронирования выбранного состояния (null — все).</summary>
    private static void ShowBookings(HotelService s, BookingState? filter)
    {
        var rows = s.GetBookings(filter).Select(b => new[]
        {
            b.Booking.Id.ToString(), b.Room.Number, b.Room.Type.Name(), b.Client.FullName,
            ConsoleUi.Date(b.Booking.CheckIn), ConsoleUi.Date(b.Booking.CheckOut),
            b.Nights.ToString(), b.Booking.Guests.ToString(),
            ConsoleUi.Money(b.Booking.TotalCost), b.State.Name()
        }).ToList();
        ConsoleUi.PrintTable(
            new[] { "№", "Номер", "Тип", "Клиент", "Заезд", "Выезд", "Ночей", "Гостей", "Сумма", "Состояние" },
            rows);
    }

    /// <summary>Выбор существующего клиента или регистрация нового. null — отмена.</summary>
    private static Client? PickClient(HotelService s)
    {
        Console.WriteLine("\nКлиент:");
        Console.WriteLine("  1. Выбрать из зарегистрированных");
        Console.WriteLine("  2. Зарегистрировать нового");
        Console.WriteLine("  0. Отмена");
        var choice = ConsoleUi.ReadInt("Выберите пункт", 0, 2);
        if (choice == 0) return null;
        if (choice == 2) return AddClient(s);

        var query = ConsoleUi.ReadString("Поиск (Enter — показать всех)", null, required: false);
        var clients = s.FindClients(query);
        if (clients.Count == 0)
        {
            Console.WriteLine("Клиенты не найдены.");
            return null;
        }
        ShowClients(clients);
        var id = ConsoleUi.ReadInt("ID клиента (0 — отмена)", 0, int.MaxValue);
        if (id == 0) return null;
        return clients.FirstOrDefault(c => c.Id == id) ?? throw new HotelException("Клиент не найден в списке");
    }

    /// <summary>Сценарий создания брони: клиент → даты → свободные номера → выбор → подтверждение.</summary>
    private static void NewBooking(HotelService s)
    {
        Console.WriteLine("\n--- Новое бронирование ---");
        var client = PickClient(s);
        if (client == null) return;

        var checkIn = ConsoleUi.ReadDate("Дата заезда");
        var checkOut = ConsoleUi.ReadDate("Дата выезда");
        var guests = ConsoleUi.ReadInt("Количество гостей", 1, 20);
        var type = ConsoleUi.ReadOptionalRoomType();

        // Ищем только свободные и подходящие по вместимости номера.
        var rooms = s.FindAvailableRooms(checkIn, checkOut, guests, type);
        if (rooms.Count == 0)
        {
            Console.WriteLine("На выбранные даты подходящих свободных номеров нет.");
            return;
        }

        // Для каждого номера сразу показываем стоимость проживания.
        var rows = rooms.Select(r =>
        {
            var (nights, total) = s.CalculateCost(r.Id, checkIn, checkOut);
            return new[]
            {
                r.Id.ToString(), r.Number, r.Type.Name(), r.Capacity.ToString(),
                ConsoleUi.Money(r.PricePerNight), nights.ToString(), ConsoleUi.Money(total)
            };
        }).ToList();
        Console.WriteLine("\nСвободные номера:");
        ConsoleUi.PrintTable(new[] { "ID", "Номер", "Тип", "Мест", "Цена за ночь", "Ночей", "Стоимость" }, rows);

        var roomId = ConsoleUi.ReadInt("ID номера для бронирования (0 — отмена)", 0, int.MaxValue);
        if (roomId == 0) return;
        var room = rooms.FirstOrDefault(r => r.Id == roomId)
                   ?? throw new HotelException("Этого номера нет в списке свободных");

        // Показываем итог и просим подтверждение перед сохранением.
        var (n, cost) = s.CalculateCost(roomId, checkIn, checkOut);
        Console.WriteLine($"\nКлиент: {client.FullName}");
        Console.WriteLine($"Номер {room.Number} ({room.Type.Name()}), {ConsoleUi.Date(checkIn)} — {ConsoleUi.Date(checkOut)}, " +
                          $"{n} ноч., {guests} гост.");
        Console.WriteLine($"Стоимость проживания: {ConsoleUi.Money(cost)}");
        if (!ConsoleUi.ReadYesNo("Подтвердить бронирование?", true)) return;

        var booking = s.CreateBooking(roomId, client.Id, checkIn, checkOut, guests);
        Console.WriteLine($"Бронирование №{booking.Id} создано.");
    }

    /// <summary>Показывает статус всех номеров (свободен/занят/недоступен) на выбранные даты.</summary>
    private static void CheckAvailability(HotelService s)
    {
        Console.WriteLine("\n--- Проверка доступности ---");
        var checkIn = ConsoleUi.ReadDate("Дата заезда");
        var checkOut = ConsoleUi.ReadDate("Дата выезда");

        var rows = new List<string[]>();
        foreach (var r in s.Rooms)
        {
            string status;
            if (!r.IsActive) status = "Недоступен (не принимает гостей)";
            else status = s.IsRoomAvailable(r.Id, checkIn, checkOut) ? "Свободен" : "Занят";

            var (nights, total) = s.CalculateCost(r.Id, checkIn, checkOut);
            rows.Add(new[]
            {
                r.Id.ToString(), r.Number, r.Type.Name(), r.Capacity.ToString(),
                status, nights.ToString(), ConsoleUi.Money(total)
            });
        }
        ConsoleUi.PrintTable(new[] { "ID", "Номер", "Тип", "Мест", "Статус", "Ночей", "Стоимость" }, rows);
    }

    /// <summary>Отмена брони: показываем только те, которые ещё можно отменить.</summary>
    private static void CancelBooking(HotelService s)
    {
        var active = s.GetBookings()
            .Where(b => b.State is BookingState.Current or BookingState.Upcoming).ToList();
        if (active.Count == 0)
        {
            Console.WriteLine("Нет бронирований, которые можно отменить.");
            return;
        }
        var rows = active.Select(b => new[]
        {
            b.Booking.Id.ToString(), b.Room.Number, b.Client.FullName,
            ConsoleUi.Date(b.Booking.CheckIn), ConsoleUi.Date(b.Booking.CheckOut),
            ConsoleUi.Money(b.Booking.TotalCost), b.State.Name()
        }).ToList();
        ConsoleUi.PrintTable(new[] { "№", "Номер", "Клиент", "Заезд", "Выезд", "Сумма", "Состояние" }, rows);

        var id = ConsoleUi.ReadInt("№ бронирования для отмены (0 — отмена действия)", 0, int.MaxValue);
        if (id == 0) return;
        if (!ConsoleUi.ReadYesNo($"Отменить бронирование №{id}?", false)) return;

        s.CancelBooking(id);
        Console.WriteLine("Бронирование отменено.");
    }
}
