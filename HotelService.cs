namespace HotelBooking;

// ============================================================
// HotelService — вся бизнес-логика приложения.
// Класс разбит на несколько файлов (partial), по одному на тему:
//   HotelService.cs              — основа (этот файл)
//   HotelService.Rooms.cs        — номера
//   HotelService.Clients.cs      — клиенты
//   HotelService.Availability.cs — доступность и стоимость
//   HotelService.Bookings.cs     — бронирования
//   HotelService.Demo.cs         — демонстрационные данные
// Сервис ничего не знает про консоль: только данные и правила.
// ============================================================
public partial class HotelService
{
    private readonly HotelData _data;   // все данные в памяти
    private readonly Action _save;      // что вызвать, чтобы сохранить данные в файл

    public HotelService(HotelData data, Action save)
    {
        _data = data;
        _save = save;
    }

    /// <summary>Сегодняшняя дата (без времени).</summary>
    public static DateOnly Today => DateOnly.FromDateTime(DateTime.Now);
}
