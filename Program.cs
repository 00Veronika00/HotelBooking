using System.Text;

namespace HotelBooking;

// Program объявлен как partial: в следующих коммитах его части
// (меню номеров, клиентов, бронирований) будут лежать в отдельных файлах.
internal static partial class Program
{
    private static void Main()
    {
        // UTF-8 нужен, чтобы русские буквы корректно отображались в консоли.
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== Система бронирования гостиничных номеров ===");
        Console.WriteLine("Проект создан. Функциональность будет добавляться по шагам.");
    }
}
