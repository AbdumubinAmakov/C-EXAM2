namespace C_EXAM2;

public class Book
{
    public string Name {get;set;}
    public string Autor {get;set;}
    public int Age {get;set;}

    public Book(string name, string autor, int age)
    {
        Name=name;
        Autor=autor;
        Age=age;
    }

    public  string TString()
    {
        return $"Название: {Name}, Автор: {Autor}, Год: {Age}";
    }
    

    public bool IsClassic()
    {
        if ((2025 - Age) >= 50)
        {
            return true;
        }
        return false;
    }
}
