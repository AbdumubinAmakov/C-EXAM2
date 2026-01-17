namespace C_EXAM2;

public record PersonRecord
{
    public string Name{get;set;}=string.Empty;
    public int Age{get;set;}
    public PersonRecord(string name, int age)
    {
        Name=name;
        Age=age;
    }

    public bool IsAdult()
    {
        if (Age >= 18)
        {
            return true;
        }
        return false;
    }
}
