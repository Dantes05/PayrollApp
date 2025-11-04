using System.Data;
using Microsoft.Data.Sqlite;
using PayrollModels;

namespace PayrollServer;

public class DatabaseService
{
    private readonly string _connectionString;
    private readonly object _lockObject = new object();

    public DatabaseService()
    {
        _connectionString = "Data Source=payroll.db";
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        lock (_lockObject)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                CREATE TABLE IF NOT EXISTS Payrolls (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Department TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    WorkVolume DECIMAL(10,2) NOT NULL,
                    UnitPrice DECIMAL(10,2) NOT NULL,
                    CalculatedSalary DECIMAL(10,2) NOT NULL
                )";

            command.ExecuteNonQuery();

            //если таблица пустая
            command.CommandText = "SELECT COUNT(*) FROM Payrolls";
            var count = Convert.ToInt64(command.ExecuteScalar());

            if (count == 0)
            {
                command.CommandText = @"
                    INSERT INTO Payrolls (Department, FullName, WorkVolume, UnitPrice, CalculatedSalary)
                    VALUES 
                    ('Цех 1', 'Иванов И.И.', 160, 500, 80000),
                    ('Цех 2', 'Петров П.П.', 140, 450, 63000),
                    ('Цех 1', 'Сидоров С.С.', 180, 550, 99000)";
                command.ExecuteNonQuery();
            }
        }
    }

    public List<Payroll> GetAllPayrolls()
    {
        lock (_lockObject)
        {
            var payrolls = new List<Payroll>();

            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Payrolls";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                payrolls.Add(new Payroll
                {
                    Id = reader.GetInt32("Id"),
                    Department = reader.GetString("Department"),
                    FullName = reader.GetString("FullName"),
                    WorkVolume = reader.GetDecimal("WorkVolume"),
                    UnitPrice = reader.GetDecimal("UnitPrice"),
                    CalculatedSalary = reader.GetDecimal("CalculatedSalary")
                });
            }

            return payrolls;
        }
    }

    public Payroll? GetPayrollById(int id)
    {
        lock (_lockObject)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT * FROM Payrolls WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                return new Payroll
                {
                    Id = reader.GetInt32("Id"),
                    Department = reader.GetString("Department"),
                    FullName = reader.GetString("FullName"),
                    WorkVolume = reader.GetDecimal("WorkVolume"),
                    UnitPrice = reader.GetDecimal("UnitPrice"),
                    CalculatedSalary = reader.GetDecimal("CalculatedSalary")
                };
            }

            return null;
        }
    }

    public bool AddPayroll(Payroll payroll)
    {
        lock (_lockObject)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO Payrolls (Department, FullName, WorkVolume, UnitPrice, CalculatedSalary)
                VALUES (@department, @fullName, @workVolume, @unitPrice, @calculatedSalary)";

            command.Parameters.AddWithValue("@department", payroll.Department);
            command.Parameters.AddWithValue("@fullName", payroll.FullName);
            command.Parameters.AddWithValue("@workVolume", payroll.WorkVolume);
            command.Parameters.AddWithValue("@unitPrice", payroll.UnitPrice);
            command.Parameters.AddWithValue("@calculatedSalary", payroll.UnitPrice * payroll.WorkVolume);

            return command.ExecuteNonQuery() > 0;
        }
    }

    public bool UpdatePayroll(Payroll payroll)
    {
        lock (_lockObject)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                UPDATE Payrolls 
                SET Department = @department, 
                    FullName = @fullName, 
                    WorkVolume = @workVolume, 
                    UnitPrice = @unitPrice,
                    CalculatedSalary = @calculatedSalary
                WHERE Id = @id";

            command.Parameters.AddWithValue("@id", payroll.Id);
            command.Parameters.AddWithValue("@department", payroll.Department);
            command.Parameters.AddWithValue("@fullName", payroll.FullName);
            command.Parameters.AddWithValue("@workVolume", payroll.WorkVolume);
            command.Parameters.AddWithValue("@unitPrice", payroll.UnitPrice);
            command.Parameters.AddWithValue("@calculatedSalary", payroll.UnitPrice * payroll.WorkVolume);

            return command.ExecuteNonQuery() > 0;
        }
    }

    public bool DeletePayroll(int id)
    {
        lock (_lockObject)
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM Payrolls WHERE Id = @id";
            command.Parameters.AddWithValue("@id", id);

            return command.ExecuteNonQuery() > 0;
        }
    }
}