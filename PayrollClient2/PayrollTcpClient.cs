using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using PayrollModels;

namespace PayrollClient2;

public class PayrollTcpClient
{
    private readonly string _serverIp;
    private readonly int _serverPort;
    private readonly int _clientId;

    public PayrollTcpClient(string serverIp, int serverPort, int clientId)
    {
        _serverIp = serverIp;
        _serverPort = serverPort;
        _clientId = clientId;
    }

    private async Task<string> SendRequestAsync(string request)
    {
        try
        {
            using var client = new TcpClient();
            await client.ConnectAsync(_serverIp, _serverPort);

            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            using var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

            await writer.WriteLineAsync(request);
            return await reader.ReadLineAsync() ?? "ERROR|Пустой ответ от сервера";
        }
        catch (Exception ex)
        {
            return $"ERROR|Ошибка подключения: {ex.Message}";
        }
    }

    public async Task<List<Payroll>> GetAllAsync()
    {
        var response = await SendRequestAsync("GET_ALL");
        if (response.StartsWith("ERROR"))
        {
            Console.WriteLine($"[Клиент {_clientId}] Ошибка: {response}");
            return new List<Payroll>();
        }

        try
        {
            return JsonSerializer.Deserialize<List<Payroll>>(response) ?? new List<Payroll>();
        }
        catch
        {
            return new List<Payroll>();
        }
    }

    public async Task<Payroll?> GetByIdAsync(int id)
    {
        var response = await SendRequestAsync($"GET_BY_ID|{id}");
        if (response.StartsWith("ERROR"))
        {
            Console.WriteLine($"[Клиент {_clientId}] Ошибка: {response}");
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<Payroll>(response);
        }
        catch
        {
            return null;
        }
    }

    public async Task<string> AddAsync(Payroll payroll)
    {
        var json = JsonSerializer.Serialize(payroll);
        return await SendRequestAsync($"ADD|{json}");
    }

    public async Task<string> UpdateAsync(Payroll payroll)
    {
        var json = JsonSerializer.Serialize(payroll);
        return await SendRequestAsync($"UPDATE|{json}");
    }

    public async Task<string> DeleteAsync(int id)
    {
        return await SendRequestAsync($"DELETE|{id}");
    }
}