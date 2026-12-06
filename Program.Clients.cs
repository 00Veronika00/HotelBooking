namespace HotelBooking;

// Часть Program: меню «Клиенты».
internal static partial class Program
{
    private static void ClientsMenu(HotelService s) =>
        Menu("КЛИЕНТЫ", "Назад",
            new[] { "Список клиентов", "Поиск клиента", "Зарегистрировать клиента", "Редактировать клиента" },
            choice =>
            {
                switch (choice)
                {
                    case 1:
                        ShowClients(s.FindClients());
                        ConsoleUi.Pause();
                        break;
                    case 2:
                    {
                        var query = ConsoleUi.ReadString("Поиск (ФИО, телефон или e-mail)");
                        ShowClients(s.FindClients(query));
                        ConsoleUi.Pause();
                        break;
                    }
                    case 3: AddClient(s); break;
                    case 4: EditClient(s); break;
                }
            });

    private static void ShowClients(IReadOnlyList<Client> clients)
    {
        var rows = clients.Select(c => new[] { c.Id.ToString(), c.FullName, c.Phone, c.Email, c.Passport }).ToList();
        ConsoleUi.PrintTable(new[] { "ID", "ФИО", "Телефон", "E-mail", "Паспорт" }, rows);
    }

    /// <summary>Регистрирует клиента и возвращает его (метод понадобится при создании брони).</summary>
    private static Client AddClient(HotelService s)
    {
        Console.WriteLine("\n--- Регистрация клиента ---");
        var name = ConsoleUi.ReadString("ФИО");
        var phone = ConsoleUi.ReadString("Телефон");
        var email = ConsoleUi.ReadString("E-mail (необязательно)", null, required: false);
        var passport = ConsoleUi.ReadString("Паспорт, серия и номер (необязательно)", null, required: false);

        var client = s.AddClient(name, phone, email, passport);
        Console.WriteLine($"Клиент зарегистрирован (ID {client.Id}).");
        return client;
    }

    private static void EditClient(HotelService s)
    {
        ShowClients(s.FindClients());
        var id = ConsoleUi.ReadInt("ID клиента для редактирования (0 — отмена)", 0, int.MaxValue);
        if (id == 0) return;
        var client = s.GetClient(id) ?? throw new HotelException("Клиент не найден");

        Console.WriteLine("\nEnter — оставить текущее значение, «-» — очистить необязательное поле.");
        var name = ConsoleUi.ReadString("ФИО", client.FullName);
        var phone = ConsoleUi.ReadString("Телефон", client.Phone);
        var email = ConsoleUi.ReadString("E-mail", client.Email, required: false);
        var passport = ConsoleUi.ReadString("Паспорт", client.Passport, required: false);

        s.UpdateClient(id, name, phone, email, passport);
        Console.WriteLine("Данные клиента обновлены.");
    }
}
