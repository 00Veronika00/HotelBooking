using System.Globalization;

namespace HotelBooking;

/// <summary>
/// Вспомогательные методы консольного ввода и вывода.
/// Все Read*-методы повторяют вопрос, пока пользователь не введёт корректное значение,
/// поэтому остальной код может не проверять ввод заново.
/// </summary>
public static class ConsoleUi
{
    public const string DateFormat = "dd.MM.yyyy";

    // ---------- ввод ----------

    /// <summary>
    /// Читает строку. Если задано current, пустой ввод (Enter) оставляет прежнее значение
    /// — так удобно редактировать. Для необязательных полей «-» очищает значение.
    /// </summary>
    public static string ReadString(string prompt, string? current = null, bool required = true)
    {
        while (true)
        {
            var hint = string.IsNullOrEmpty(current) ? "" : $" [{current}]";
            Console.Write($"{prompt}{hint}: ");
            var text = (Console.ReadLine() ?? "").Trim();

            if (text.Length == 0)
            {
                if (!string.IsNullOrEmpty(current)) return current;   // оставить как было
                if (!required) return "";                             // необязательное поле пустое
                Console.WriteLine("  Поле не может быть пустым.");
                continue;
            }
            if (text == "-" && !required) return "";                  // «-» очищает поле
            return text;
        }
    }

    /// <summary>Читает целое число в диапазоне [min; max].</summary>
    public static int ReadInt(string prompt, int min, int max, int? current = null)
    {
        while (true)
        {
            var hint = current == null ? "" : $" [{current}]";
            Console.Write($"{prompt}{hint}: ");
            var text = (Console.ReadLine() ?? "").Trim();

            if (text.Length == 0 && current != null) return current.Value;
            if (int.TryParse(text, out var value) && value >= min && value <= max) return value;
            Console.WriteLine($"  Введите целое число от {min} до {max}.");
        }
    }

    /// <summary>Читает положительное число (цену). Запятая и точка принимаются одинаково.</summary>
    public static decimal ReadDecimal(string prompt, decimal? current = null)
    {
        while (true)
        {
            var hint = current == null ? "" : $" [{Money(current.Value)}]";
            Console.Write($"{prompt}{hint}: ");
            var text = (Console.ReadLine() ?? "").Trim().Replace(',', '.');

            if (text.Length == 0 && current != null) return current.Value;
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) && value > 0)
                return Math.Round(value, 2);
            Console.WriteLine("  Введите положительное число, например 3500 или 4200.50.");
        }
    }

    /// <summary>Читает дату в формате ДД.ММ.ГГГГ.</summary>
    public static DateOnly ReadDate(string prompt)
    {
        while (true)
        {
            Console.Write($"{prompt} (ДД.ММ.ГГГГ): ");
            var text = (Console.ReadLine() ?? "").Trim();
            if (DateOnly.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
                return date;
            Console.WriteLine("  Неверная дата. Пример: 15.12.2026");
        }
    }

    /// <summary>Вопрос «да/нет». Enter выбирает значение по умолчанию.</summary>
    public static bool ReadYesNo(string prompt, bool defaultValue)
    {
        while (true)
        {
            Console.Write($"{prompt} (д/н) [{(defaultValue ? "д" : "н")}]: ");
            var text = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
            if (text.Length == 0) return defaultValue;
            if (text is "д" or "да" or "y" or "yes") return true;
            if (text is "н" or "нет" or "n" or "no") return false;
            Console.WriteLine("  Ответьте «д» или «н».");
        }
    }

    /// <summary>Показывает список типов номеров и читает выбор.</summary>
    public static RoomType ReadRoomType(string prompt, RoomType? current = null)
    {
        foreach (var type in Enum.GetValues<RoomType>())
            Console.WriteLine($"  {(int)type}. {type.Name()}");
        var first = (int)Enum.GetValues<RoomType>().First();
        var last = (int)Enum.GetValues<RoomType>().Last();
        return (RoomType)ReadInt(prompt, first, last, current == null ? null : (int)current);
    }

    /// <summary>Тип номера или null («любой») — для поиска свободных номеров.</summary>
    public static RoomType? ReadOptionalRoomType()
    {
        Console.WriteLine("  0. Любой");
        foreach (var type in Enum.GetValues<RoomType>())
            Console.WriteLine($"  {(int)type}. {type.Name()}");
        var last = (int)Enum.GetValues<RoomType>().Last();
        var value = ReadInt("Тип номера", 0, last);
        return value == 0 ? null : (RoomType)value;
    }

    /// <summary>Ждёт Enter, чтобы пользователь успел прочитать выведенную таблицу.</summary>
    public static void Pause()
    {
        Console.Write("\nНажмите Enter, чтобы продолжить...");
        Console.ReadLine();
    }

    // ---------- вывод ----------

    /// <summary>Форматирует сумму: 12500 → «12 500.00 руб.».</summary>
    public static string Money(decimal value) =>
        value.ToString("#,##0.00", CultureInfo.InvariantCulture).Replace(',', ' ') + " руб.";

    public static string Date(DateOnly date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);

    /// <summary>Обрезает длинный текст, чтобы таблица не «разъезжалась».</summary>
    public static string Truncate(string text, int max) =>
        text.Length <= max ? text : text[..(max - 1)] + "…";

    /// <summary>Печатает таблицу; ширина каждого столбца подбирается по самой длинной ячейке.</summary>
    public static void PrintTable(string[] headers, List<string[]> rows)
    {
        // 1. Считаем ширину столбцов.
        var widths = new int[headers.Length];
        for (var i = 0; i < headers.Length; i++)
        {
            widths[i] = headers[i].Length;
            foreach (var row in rows)
                widths[i] = Math.Max(widths[i], row[i].Length);
        }

        // 2. Локальная функция: собирает строку таблицы, дополняя ячейки пробелами.
        string Line(string[] cells) =>
            string.Join(" | ", cells.Select((cell, i) => cell.PadRight(widths[i])));

        // 3. Выводим заголовок, разделитель и строки.
        Console.WriteLine();
        Console.WriteLine(Line(headers));
        Console.WriteLine(new string('-', widths.Sum() + 3 * (widths.Length - 1)));
        foreach (var row in rows)
            Console.WriteLine(Line(row));
        Console.WriteLine($"Всего записей: {rows.Count}");
    }
}
