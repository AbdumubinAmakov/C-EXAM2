namespace C_EXAM2;

public class Student
{
    public string Name{get;set;}=string.Empty;
    public int Age{get;set;}
    public Student(string name)
    {
        Name=name;
        Age=18;
    }
    public Student(string name, int age)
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
