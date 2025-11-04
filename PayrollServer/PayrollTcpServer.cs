using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using PayrollModels;

namespace PayrollServer;

public class PayrollTcpServer
{
    private readonly TcpListener _listener;
    private readonly DatabaseService _databaseService;
    private bool _isRunning;
    private int _clientCounter = 0;
    private readonly Random _random = new Random();

    public PayrollTcpServer(string ipAddress, int port)
    {
        _listener = new TcpListener(IPAddress.Parse(ipAddress), port);
        _databaseService = new DatabaseService();
    }

    public void Start()
    {
        _isRunning = true;
        _listener.Start();
        Console.WriteLine("Сервер запущен. Ожидание подключений...");
        Console.WriteLine($"IP: {GetLocalIPAddress()}, Port: 8888");

        while (_isRunning)
        {
            try
            {
                var client = _listener.AcceptTcpClient();
                var clientId = Interlocked.Increment(ref _clientCounter);
                ThreadPool.QueueUserWorkItem(HandleClient, new ClientInfo { Client = client, Id = clientId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    public void Stop()
    {
        _isRunning = false;
        _listener.Stop();
    }

    private string GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                return ip.ToString();
            }
        }
        return "127.0.0.1";
    }

    private async void HandleClient(object obj)
    {
        var clientInfo = (ClientInfo)obj;
        using (var client = clientInfo.Client)
        {
            var stream = client.GetStream();
            var reader = new StreamReader(stream, Encoding.UTF8);
            var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            try
            {
                Console.WriteLine($"Клиент #{clientInfo.Id} подключен: {client.Client.RemoteEndPoint}");

                while (client.Connected)
                {
                    var request = await reader.ReadLineAsync();
                    if (string.IsNullOrEmpty(request)) continue;

                    Console.WriteLine($"Клиент #{clientInfo.Id} запрос: {request}");
                    var response = await ProcessRequestAsync(request);
                    await writer.WriteLineAsync(response);
                    Console.WriteLine($"Клиент #{clientInfo.Id} ответ отправлен");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка обработки клиента #{clientInfo.Id}: {ex.Message}");
            }
            finally
            {
                Console.WriteLine($"Клиент #{clientInfo.Id} отключен");
            }
        }
    }

    private async Task<string> ProcessRequestAsync(string request)
    {
        try
        {
            //задержки
            await Task.Delay(_random.Next(100, 500));

            var parts = request.Split('|');
            var command = parts[0];

            switch (command)
            {
                case "GET_ALL":
                    var all = _databaseService.GetAllPayrolls();
                    return JsonSerializer.Serialize(all);

                case "GET_BY_ID":
                    if (parts.Length < 2) return "ERROR|Не указан ID";
                    if (int.TryParse(parts[1], out int id1))
                    {
                        var item = _databaseService.GetPayrollById(id1);
                        return item != null ? JsonSerializer.Serialize(item) : "ERROR|Запись не найдена";
                    }
                    return "ERROR|Неверный формат ID";

                case "ADD":
                    if (parts.Length < 2) return "ERROR|Не указаны данные";
                    var addData = JsonSerializer.Deserialize<Payroll>(parts[1]);
                    if (addData == null) return "ERROR|Неверный формат данных";

                    return _databaseService.AddPayroll(addData) ? "OK|Запись добавлена" : "ERROR|Ошибка добавления";

                case "UPDATE":
                    if (parts.Length < 2) return "ERROR|Не указаны данные";
                    var updateData = JsonSerializer.Deserialize<Payroll>(parts[1]);
                    if (updateData == null) return "ERROR|Неверный формат данных";

                    return _databaseService.UpdatePayroll(updateData) ? "OK|Запись обновлена" : "ERROR|Запись не найдена";

                case "DELETE":
                    if (parts.Length < 2) return "ERROR|Не указан ID";
                    if (int.TryParse(parts[1], out int id2))
                    {
                        return _databaseService.DeletePayroll(id2) ? "OK|Запись удалена" : "ERROR|Запись не найдена";
                    }
                    return "ERROR|Неверный формат ID";

                default:
                    return "ERROR|Неизвестная команда";
            }
        }
        catch (Exception ex)
        {
            return $"ERROR|Ошибка обработки: {ex.Message}";
        }
    }

    private class ClientInfo
    {
        public TcpClient Client { get; set; } = null!;
        public int Id { get; set; }
    }
}