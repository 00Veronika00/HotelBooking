namespace HotelBooking;

// Часть HotelService: управление номерным фондом.
public partial class HotelService
{
    /// <summary>Все номера, отсортированные по номеру комнаты (101, 102, 201...).</summary>
    public IReadOnlyList<Room> Rooms => _data.Rooms
        .OrderBy(r => int.TryParse(r.Number, out var n) ? n : int.MaxValue)
        .ThenBy(r => r.Number)
        .ToList();

    public Room? GetRoom(int id) => _data.Rooms.FirstOrDefault(r => r.Id == id);

    /// <summary>Добавляет номер. При неверных данных бросает HotelException.</summary>
    public Room AddRoom(string number, RoomType type, int capacity, decimal pricePerNight,
        string description = "", bool isActive = true)
    {
        number = number.Trim();
        ValidateRoom(number, capacity, pricePerNight, null);

        var room = new Room
        {
            Id = _data.NextRoomId++,    // выдаём следующий свободный Id
            Number = number,
            Type = type,
            Capacity = capacity,
            PricePerNight = pricePerNight,
            Description = description.Trim(),
            IsActive = isActive
        };
        _data.Rooms.Add(room);
        _save();
        return room;
    }

    /// <summary>Изменяет данные существующего номера.</summary>
    public void UpdateRoom(int id, string number, RoomType type, int capacity, decimal pricePerNight,
        string description, bool isActive)
    {
        var room = GetRoom(id) ?? throw new HotelException("Номер не найден");
        number = number.Trim();
        ValidateRoom(number, capacity, pricePerNight, id);

        room.Number = number;
        room.Type = type;
        room.Capacity = capacity;
        room.PricePerNight = pricePerNight;
        room.Description = description.Trim();
        room.IsActive = isActive;
        _save();
    }

    /// <summary>Удаляет номер. Если по нему были бронирования — запрещено (сломается история).</summary>
    public void DeleteRoom(int id)
    {
        var room = GetRoom(id) ?? throw new HotelException("Номер не найден");
        if (_data.Bookings.Any(b => b.RoomId == id))
            throw new HotelException(
                "Нельзя удалить номер, по которому есть бронирования. " +
                "Вместо этого сделайте его недоступным при редактировании.");
        _data.Rooms.Remove(room);
        _save();
    }

    /// <summary>Общая проверка данных номера. exceptId — Id редактируемого номера (его не считаем дублем).</summary>
    private void ValidateRoom(string number, int capacity, decimal price, int? exceptId)
    {
        if (string.IsNullOrWhiteSpace(number))
            throw new HotelException("Укажите номер комнаты");
        if (capacity <= 0)
            throw new HotelException("Вместимость должна быть больше нуля");
        if (price <= 0)
            throw new HotelException("Стоимость должна быть больше нуля");
        if (_data.Rooms.Any(r => r.Id != exceptId &&
                                 r.Number.Equals(number, StringComparison.OrdinalIgnoreCase)))
            throw new HotelException($"Номер {number} уже существует");
    }
}
