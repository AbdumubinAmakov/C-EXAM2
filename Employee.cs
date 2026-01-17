namespace C_EXAM2;

public class Employee
{
    public string Name{get;set;}=string.Empty;
    public double Age{get;set;}

    public Employee(string name, double age)
    {
        Name=name;
        Age=age;
    }

    public double IncreaseSalary(double percent)
    {
        return Age+(Age*percent/100);
    }
    public void ShowInfo()
    {
        Console.WriteLine($"Имя: {Name}, Зарплата: {Age}");
    }
}
