namespace HotelBooking;

// Часть HotelService: демонстрационные данные для первого запуска.
public partial class HotelService
{
    /// <summary>Добавляет несколько номеров и клиентов, чтобы сразу можно было пробовать программу.</summary>
    public void SeedDemo()
    {
        AddRoom("101", RoomType.Standard, 2, 3500, "Двуспальная кровать, душ");
        AddRoom("102", RoomType.Standard, 2, 3500, "Две односпальные кровати");
        AddRoom("201", RoomType.SemiLuxe, 3, 5200, "Гостиная зона, ванна");
        AddRoom("202", RoomType.Family, 4, 6800, "Две спальни");
        AddRoom("301", RoomType.Luxe, 2, 9500, "Вид на город, джакузи");
        AddRoom("302", RoomType.Apartment, 5, 14000, "Кухня, две спальни, гостиная");

        AddClient("Иванов Иван Иванович", "+7 900 111-22-33", "ivanov@example.com", "4510 123456");
        AddClient("Петрова Анна Сергеевна", "+7 911 222-33-44", "petrova@example.com", "4611 654321");
    }
}
