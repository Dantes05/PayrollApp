using PayrollClient2;
using PayrollModels;

class Program
{
    private static int _clientCounter = 0;

    static async Task Main(string[] args)
    {
        Console.WriteLine("=== Payroll Client (SQLite + TCP/IP) ===");
        Console.WriteLine("1. Запустить один клиент");
        Console.WriteLine("2. Запустить несколько клиентов для тестирования");
        Console.Write("Выберите режим: ");

        var choice = Console.ReadLine();

        if (choice == "2")
        {
            await RunMultipleClientsAsync();
        }
        else
        {
            await RunSingleClientAsync();
        }
    }

    static async Task RunSingleClientAsync()
    {
        var clientId = Interlocked.Increment(ref _clientCounter);
        var client = new PayrollTcpClient("127.0.0.1", 8888, clientId);

        Console.WriteLine($"=== Клиент #{clientId} ===");

        while (true)
        {
            Console.Clear();
            Console.WriteLine($"=== Клиент #{clientId} ===");
            Console.WriteLine("1. Показать все записи");
            Console.WriteLine("2. Найти запись по ID");
            Console.WriteLine("3. Добавить запись");
            Console.WriteLine("4. Обновить запись");
            Console.WriteLine("5. Удалить запись");
            Console.WriteLine("6. Выход");
            Console.Write("Выберите действие: ");

            var choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        await ShowAllRecordsAsync(client, clientId);
                        break;
                    case "2":
                        await FindRecordAsync(client, clientId);
                        break;
                    case "3":
                        await AddRecordAsync(client, clientId);
                        break;
                    case "4":
                        await UpdateRecordAsync(client, clientId);
                        break;
                    case "5":
                        await DeleteRecordAsync(client, clientId);
                        break;
                    case "6":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Клиент {clientId}] Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для продолжения...");
            Console.ReadKey();
        }
    }

    static async Task RunMultipleClientsAsync()
    {
        Console.Write("Сколько клиентов запустить? ");
        if (!int.TryParse(Console.ReadLine(), out int clientCount) || clientCount < 1)
        {
            clientCount = 3;
        }

        var tasks = new List<Task>();

        for (int i = 0; i < clientCount; i++)
        {
            int clientId = i + 1;
            var task = RunClientThreadAsync(clientId);
            tasks.Add(task);
            await Task.Delay(100);
        }

        Console.WriteLine($"\nЗапущено {clientCount} клиентов. Нажмите Enter для завершения...");
        Console.ReadLine();
    }

    static async Task RunClientThreadAsync(int clientId)
    {
        var client = new PayrollTcpClient("127.0.0.1", 8888, clientId);
        var random = new Random();

        Console.WriteLine($"[Клиент {clientId}] Запущен");

        try
        {
            for (int i = 0; i < 10; i++)
            {
                var operation = random.Next(1, 6);

                switch (operation)
                {
                    case 1:
                        var records = await client.GetAllAsync();
                        Console.WriteLine($"[Клиент {clientId}] Получено записей: {records.Count}");
                        break;

                    case 2:
                        var allRecords = await client.GetAllAsync();
                        if (allRecords.Count > 0)
                        {
                            var randomId = allRecords[random.Next(allRecords.Count)].Id;
                            var record = await client.GetByIdAsync(randomId);
                            if (record != null)
                            {
                                Console.WriteLine($"[Клиент {clientId}] Найдена запись: {record.FullName}");
                            }
                        }
                        break;

                    case 3:
                        var newPayroll = new Payroll(
                            0,
                            $"Цех {random.Next(1, 4)}",
                            $"Сотрудник-{clientId}-{random.Next(1000)}",
                            random.Next(100, 200),
                            random.Next(400, 600)
                        );
                        var result = await client.AddAsync(newPayroll);
                        Console.WriteLine($"[Клиент {clientId}] Добавление: {result}");
                        break;

                    case 4:
                        var updateRecords = await client.GetAllAsync();
                        if (updateRecords.Count > 0)
                        {
                            var updateRecord = updateRecords[random.Next(updateRecords.Count)];
                            updateRecord.WorkVolume += 10;
                            var updateResult = await client.UpdateAsync(updateRecord);
                            Console.WriteLine($"[Клиент {clientId}] Обновление: {updateResult}");
                        }
                        break;

                    case 5:
                        if (random.Next(10) == 0)
                        {
                            var deleteRecords = await client.GetAllAsync();
                            if (deleteRecords.Count > 2)
                            {
                                var deleteId = deleteRecords[random.Next(deleteRecords.Count)].Id;
                                var deleteResult = await client.DeleteAsync(deleteId);
                                Console.WriteLine($"[Клиент {clientId}] Удаление: {deleteResult}");
                            }
                        }
                        break;
                }

                await Task.Delay(random.Next(500, 2000));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Клиент {clientId}] Ошибка: {ex.Message}");
        }

        Console.WriteLine($"[Клиент {clientId}] Завершил работу");
    }

    static async Task ShowAllRecordsAsync(PayrollTcpClient client, int clientId)
    {
        Console.WriteLine($"[Клиент {clientId}] Загрузка данных...");
        var records = await client.GetAllAsync();
        Console.WriteLine($"\n=== Все записи ===");
        foreach (var record in records)
        {
            Console.WriteLine(record);
        }
        Console.WriteLine($"Всего записей: {records.Count}");
    }

    static async Task FindRecordAsync(PayrollTcpClient client, int clientId)
    {
        Console.Write("Введите ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine($"[Клиент {clientId}] Поиск...");
            var record = await client.GetByIdAsync(id);
            if (record != null)
                Console.WriteLine($"\nНайдена запись:\n{record}");
            else
                Console.WriteLine("Запись не найдена");
        }
        else
        {
            Console.WriteLine("Неверный формат ID");
        }
    }

    static async Task AddRecordAsync(PayrollTcpClient client, int clientId)
    {
        Console.WriteLine("\n=== Добавление записи ===");

        Console.Write("Цех: ");
        var department = Console.ReadLine();

        Console.Write("ФИО: ");
        var fullName = Console.ReadLine();

        Console.Write("Объем работы: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal workVolume))
        {
            Console.WriteLine("Неверный формат объема");
            return;
        }

        Console.Write("Расценка: ");
        if (!decimal.TryParse(Console.ReadLine(), out decimal unitPrice))
        {
            Console.WriteLine("Неверный формат расценки");
            return;
        }

        var payroll = new Payroll(0, department ?? "", fullName ?? "", workVolume, unitPrice);
        Console.WriteLine($"[Клиент {clientId}] Добавление...");
        var result = await client.AddAsync(payroll);
        Console.WriteLine(result);
    }

    static async Task UpdateRecordAsync(PayrollTcpClient client, int clientId)
    {
        Console.Write("Введите ID для обновления: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Неверный формат ID");
            return;
        }

        Console.WriteLine($"[Клиент {clientId}] Поиск записи...");
        var existing = await client.GetByIdAsync(id);
        if (existing == null)
        {
            Console.WriteLine("Запись не найдена");
            return;
        }

        Console.WriteLine($"Текущая запись:\n{existing}");
        Console.WriteLine("\nВведите новые данные (Enter - оставить текущее):");

        Console.Write($"Цех ({existing.Department}): ");
        var department = Console.ReadLine();
        if (string.IsNullOrEmpty(department)) department = existing.Department;

        Console.Write($"ФИО ({existing.FullName}): ");
        var fullName = Console.ReadLine();
        if (string.IsNullOrEmpty(fullName)) fullName = existing.FullName;

        Console.Write($"Объем работы ({existing.WorkVolume}): ");
        var workVolumeStr = Console.ReadLine();
        var workVolume = string.IsNullOrEmpty(workVolumeStr) ? existing.WorkVolume : decimal.Parse(workVolumeStr);

        Console.Write($"Расценка ({existing.UnitPrice}): ");
        var unitPriceStr = Console.ReadLine();
        var unitPrice = string.IsNullOrEmpty(unitPriceStr) ? existing.UnitPrice : decimal.Parse(unitPriceStr);

        var updated = new Payroll(id, department, fullName, workVolume, unitPrice);
        Console.WriteLine($"[Клиент {clientId}] Обновление...");
        var result = await client.UpdateAsync(updated);
        Console.WriteLine(result);
    }

    static async Task DeleteRecordAsync(PayrollTcpClient client, int clientId)
    {
        Console.Write("Введите ID для удаления: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine($"[Клиент {clientId}] Удаление...");
            var result = await client.DeleteAsync(id);
            Console.WriteLine(result);
        }
        else
        {
            Console.WriteLine("Неверный формат ID");
        }
    }
}