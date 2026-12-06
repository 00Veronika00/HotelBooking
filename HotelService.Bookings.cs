namespace HotelBooking;

// Часть HotelService: создание, отмена и просмотр бронирований.
public partial class HotelService
{
    /// <summary>Создаёт бронирование после всех проверок.</summary>
    public Booking CreateBooking(int roomId, int clientId, DateOnly checkIn, DateOnly checkOut,
        int guests, DateOnly? today = null)
    {
        // Проверки идут от простых к сложным; первая же ошибка прерывает создание.
        ValidatePeriod(checkIn, checkOut, today, allowPast: false);
        if (guests <= 0)
            throw new HotelException("Количество гостей должно быть больше нуля");

        var room = GetRoom(roomId) ?? throw new HotelException("Номер не найден");
        if (GetClient(clientId) == null)
            throw new HotelException("Клиент не найден");
        if (guests > room.Capacity)
            throw new HotelException($"Номер {room.Number} рассчитан максимум на {room.Capacity} чел.");
        if (!IsRoomAvailable(roomId, checkIn, checkOut))
            throw new HotelException($"Номер {room.Number} недоступен на выбранные даты");

        var (_, total) = CalculateCost(roomId, checkIn, checkOut);
        var booking = new Booking
        {
            Id = _data.NextBookingId++,
            RoomId = roomId,
            ClientId = clientId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            Guests = guests,
            TotalCost = total,      // фиксируем цену: позже тариф номера может измениться
            CreatedAt = DateTime.Now
        };
        _data.Bookings.Add(booking);
        _save();
        return booking;
    }

    /// <summary>
    /// Отменяет бронирование. Запись не удаляется, а помечается IsCancelled:
    /// так остаётся история. Завершённые и уже отменённые брони отменить нельзя.
    /// </summary>
    public void CancelBooking(int bookingId, DateOnly? today = null)
    {
        var booking = _data.Bookings.FirstOrDefault(b => b.Id == bookingId)
                      ?? throw new HotelException("Бронирование не найдено");

        var state = GetState(booking, today);
        if (state == BookingState.Cancelled)
            throw new HotelException("Бронирование уже отменено");
        if (state == BookingState.Completed)
            throw new HotelException("Завершённое бронирование отменить нельзя");

        booking.IsCancelled = true;
        _save();
    }

    /// <summary>Вычисляет состояние брони по датам (в файле оно не хранится).</summary>
    public static BookingState GetState(Booking booking, DateOnly? today = null)
    {
        var now = today ?? Today;
        if (booking.IsCancelled) return BookingState.Cancelled;
        if (booking.CheckOut <= now) return BookingState.Completed;  // уже выехали
        if (booking.CheckIn <= now) return BookingState.Current;     // заехали, ещё не выехали
        return BookingState.Upcoming;
    }

    /// <summary>Список бронирований. filter == null — показать все. Новые даты — сверху.</summary>
    public IReadOnlyList<BookingInfo> GetBookings(BookingState? filter = null, DateOnly? today = null)
    {
        var result = new List<BookingInfo>();
        foreach (var b in _data.Bookings.OrderByDescending(b => b.CheckIn).ThenByDescending(b => b.Id))
        {
            var state = GetState(b, today);
            if (filter != null && state != filter) continue;

            var room = GetRoom(b.RoomId)!;      // ! — номер гарантированно есть (удалять нельзя)
            var client = GetClient(b.ClientId)!;
            result.Add(new BookingInfo(b, room, client, state, b.CheckOut.DayNumber - b.CheckIn.DayNumber));
        }
        return result;
    }
}
