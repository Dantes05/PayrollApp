using PayrollServer;

class Program
{
    static void Main(string[] args)
    {
        var server = new PayrollTcpServer("127.0.0.1", 8888);

        Console.CancelKeyPress += (sender, e) =>
        {
            e.Cancel = true;
            server.Stop();
            Console.WriteLine("Сервер остановлен");
        };

        try
        {
            server.Start();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка запуска сервера: {ex.Message}");
        }
    }
}