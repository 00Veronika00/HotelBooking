namespace HotelBooking;

// Часть HotelService: проверка доступности номеров и расчёт стоимости.
public partial class HotelService
{
    /// <summary>
    /// Проверяет корректность периода. allowPast = true разрешает даты в прошлом
    /// (нужно для просмотра и расчётов, но не для создания новой брони).
    /// </summary>
    private static void ValidatePeriod(DateOnly checkIn, DateOnly checkOut, DateOnly? today, bool allowPast)
    {
        if (checkOut <= checkIn)
            throw new HotelException("Дата выезда должна быть позже даты заезда");
        if (!allowPast && checkIn < (today ?? Today))
            throw new HotelException("Дата заезда не может быть в прошлом");
    }

    /// <summary>
    /// Свободен ли номер на период [заезд; выезд).
    /// Два периода пересекаются, если начало одного раньше конца другого И наоборот:
    ///     b.CheckIn &lt; checkOut  &amp;&amp;  b.CheckOut &gt; checkIn
    /// Знаки строгие, поэтому день выезда одного гостя может быть днём заезда другого.
    /// Отменённые брони не учитываются.
    /// </summary>
    public bool IsRoomAvailable(int roomId, DateOnly checkIn, DateOnly checkOut)
    {
        ValidatePeriod(checkIn, checkOut, null, allowPast: true);

        var room = GetRoom(roomId);
        if (room == null || !room.IsActive)
            return false;   // номера нет или он выведен из эксплуатации

        return !_data.Bookings.Any(b =>
            b.RoomId == roomId && !b.IsCancelled &&
            b.CheckIn < checkOut && b.CheckOut > checkIn);
    }

    /// <summary>Свободные номера на период с учётом числа гостей и (необязательно) типа номера.</summary>
    public IReadOnlyList<Room> FindAvailableRooms(DateOnly checkIn, DateOnly checkOut, int guests,
        RoomType? type = null, DateOnly? today = null)
    {
        ValidatePeriod(checkIn, checkOut, today, allowPast: false);
        if (guests <= 0)
            throw new HotelException("Количество гостей должно быть больше нуля");

        return Rooms
            .Where(r => r.Capacity >= guests)               // хватает мест
            .Where(r => type == null || r.Type == type)     // нужный тип (если задан)
            .Where(r => IsRoomAvailable(r.Id, checkIn, checkOut))
            .ToList();
    }

    /// <summary>Количество ночей и итоговая стоимость проживания = ночи × цена за ночь.</summary>
    public (int Nights, decimal Total) CalculateCost(int roomId, DateOnly checkIn, DateOnly checkOut)
    {
        ValidatePeriod(checkIn, checkOut, null, allowPast: true);

        var room = GetRoom(roomId) ?? throw new HotelException("Номер не найден");
        var nights = checkOut.DayNumber - checkIn.DayNumber;    // разница в днях
        return (nights, nights * room.PricePerNight);
    }
}
