using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HotelBooking;

/// <summary>Хранение данных в JSON-файле (вместо базы данных).</summary>
public static class JsonStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                                   // красивый вывод с отступами
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,  // кириллица в файле без \uXXXX
        Converters = { new JsonStringEnumConverter() }          // enum пишем словами, а не числами
    };

    /// <summary>Читает данные из файла. Если файла нет — возвращает пустую базу.</summary>
    public static HotelData Load(string path)
    {
        if (!File.Exists(path))
            return new HotelData();

        try
        {
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<HotelData>(json, Options) ?? new HotelData();
        }
        catch (JsonException)
        {
            // Файл повреждён: сохраняем копию, чтобы не потерять данные, и начинаем с чистой базы.
            var backup = path + ".broken";
            File.Copy(path, backup, true);
            Console.WriteLine($"Файл данных повреждён. Копия сохранена в {backup}, создана новая база.");
            return new HotelData();
        }
    }

    /// <summary>Записывает данные в файл.</summary>
    public static void Save(string path, HotelData data)
    {
        var json = JsonSerializer.Serialize(data, Options);

        // Сначала пишем во временный файл, затем заменяем им основной:
        // так при сбое посреди записи старые данные не пропадут.
        var temp = path + ".tmp";
        File.WriteAllText(temp, json);
        File.Move(temp, path, true);
    }
}
