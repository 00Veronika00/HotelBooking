namespace HotelBooking;

// Часть HotelService: регистрация и редактирование клиентов.
public partial class HotelService
{
    public Client? GetClient(int id) => _data.Clients.FirstOrDefault(c => c.Id == id);

    /// <summary>Список клиентов. Если задан search — ищет по ФИО, телефону и e-mail (без учёта регистра).</summary>
    public IReadOnlyList<Client> FindClients(string search = "")
    {
        var query = search.Trim();
        return _data.Clients
            .Where(c => query.Length == 0 ||
                        c.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Phone.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                        c.Email.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(c => c.FullName)
            .ToList();
    }

    /// <summary>Регистрирует нового клиента. Обязательны ФИО и телефон.</summary>
    public Client AddClient(string fullName, string phone, string email = "", string passport = "")
    {
        ValidateClient(fullName, phone);

        var client = new Client
        {
            Id = _data.NextClientId++,
            FullName = fullName.Trim(),
            Phone = phone.Trim(),
            Email = email.Trim(),
            Passport = passport.Trim()
        };
        _data.Clients.Add(client);
        _save();
        return client;
    }

    /// <summary>Изменяет данные клиента.</summary>
    public void UpdateClient(int id, string fullName, string phone, string email, string passport)
    {
        var client = GetClient(id) ?? throw new HotelException("Клиент не найден");
        ValidateClient(fullName, phone);

        client.FullName = fullName.Trim();
        client.Phone = phone.Trim();
        client.Email = email.Trim();
        client.Passport = passport.Trim();
        _save();
    }

    private static void ValidateClient(string fullName, string phone)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new HotelException("Укажите ФИО клиента");
        if (string.IsNullOrWhiteSpace(phone))
            throw new HotelException("Укажите телефон клиента");
    }
}
