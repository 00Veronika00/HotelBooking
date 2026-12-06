namespace HotelBooking;

// ============================================================
// Модели данных. Здесь описано, ЧТО хранит программа:
// номера, клиентов и бронирования. Логики здесь нет.
// ============================================================

/// <summary>Тип гостиничного номера.</summary>
public enum RoomType
{
    Standard = 1,
    SemiLuxe = 2,
    Luxe = 3,
    Family = 4,
    Apartment = 5
}

/// <summary>Состояние бронирования. Не хранится в файле, а вычисляется по датам.</summary>
public enum BookingState
{
    Upcoming,   // ещё не заехали
    Current,    // сейчас проживают
    Completed,  // уже выехали
    Cancelled   // отменено
}

/// <summary>Русские названия для перечислений (для вывода на экран).</summary>
public static class EnumNames
{
    // Методы расширения: можно писать room.Type.Name()
    public static string Name(this RoomType type) => type switch
    {
        RoomType.Standard => "Стандарт",
        RoomType.SemiLuxe => "Полулюкс",
        RoomType.Luxe => "Люкс",
        RoomType.Family => "Семейный",
        RoomType.Apartment => "Апартаменты",
        _ => type.ToString()
    };

    public static string Name(this BookingState state) => state switch
    {
        BookingState.Upcoming => "Предстоящее",
        BookingState.Current => "Текущее",
        BookingState.Completed => "Завершено",
        BookingState.Cancelled => "Отменено",
        _ => state.ToString()
    };
}

/// <summary>Гостиничный номер.</summary>
public class Room
{
    public int Id { get; set; }                 // уникальный идентификатор
    public string Number { get; set; } = "";    // номер на двери, например "101"
    public RoomType Type { get; set; }          // тип номера
    public int Capacity { get; set; }           // вместимость (человек)
    public decimal PricePerNight { get; set; }  // стоимость за ночь
    public string Description { get; set; } = "";

    /// <summary>false — номер временно не принимает гостей (ремонт и т.п.).</summary>
    public bool IsActive { get; set; } = true;
}

/// <summary>Клиент гостиницы.</summary>
public class Client
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Email { get; set; } = "";
    public string Passport { get; set; } = "";
}

/// <summary>
/// Бронирование. Период проживания: [CheckIn; CheckOut) —
/// ночь с даты выезда уже не оплачивается и номер в этот день свободен.
/// </summary>
public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }             // ссылка на Room.Id
    public int ClientId { get; set; }           // ссылка на Client.Id
    public DateOnly CheckIn { get; set; }       // дата заезда
    public DateOnly CheckOut { get; set; }      // дата выезда
    public int Guests { get; set; }
    public decimal TotalCost { get; set; }      // стоимость фиксируется в момент брони
    public bool IsCancelled { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>Бронирование вместе с данными номера и клиента (удобно для вывода в таблицу).</summary>
public record BookingInfo(Booking Booking, Room Room, Client Client, BookingState State, int Nights);

/// <summary>Все данные программы. Именно этот объект сохраняется в JSON-файл.</summary>
public class HotelData
{
    public List<Room> Rooms { get; set; } = new();
    public List<Client> Clients { get; set; } = new();
    public List<Booking> Bookings { get; set; } = new();

    // Счётчики для выдачи новых Id (чтобы Id не повторялись после удаления записей).
    public int NextRoomId { get; set; } = 1;
    public int NextClientId { get; set; } = 1;
    public int NextBookingId { get; set; } = 1;
}

/// <summary>Ошибка бизнес-логики: её текст безопасно показывать пользователю.</summary>
public class HotelException : Exception
{
    public HotelException(string message) : base(message) { }
}
