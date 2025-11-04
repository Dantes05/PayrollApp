namespace PayrollModels;

public class Payroll
{
    public int Id { get; set; }
    public string Department { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public decimal WorkVolume { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal CalculatedSalary { get; set; }

    public Payroll() { }

    public Payroll(int id, string department, string fullName,
                  decimal workVolume, decimal unitPrice)
    {
        Id = id;
        Department = department;
        FullName = fullName;
        WorkVolume = workVolume;
        UnitPrice = unitPrice;
        CalculatedSalary = unitPrice * workVolume;
    }

    public void CalculateSalary()
    {
        CalculatedSalary = UnitPrice * WorkVolume;
    }

    public override string ToString()
    {
        return $"ID: {Id}, Цех: {Department}, ФИО: {FullName}, " +
               $"Объем: {WorkVolume}, Расценка: {UnitPrice}, Зарплата: {CalculatedSalary}";
    }
}