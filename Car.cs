namespace C_EXAM2;

public class Car
{
    public string Marc {get;set;}
    public int Vipusk {get;set;}
    public int Probeg {get;set;}

    public Car(string marc, int vipusk, int probeg)
    {
        Marc=marc;
        Vipusk=vipusk;
        Probeg=probeg;
    }

    public void ShowInfo()
    {
        Console.WriteLine($"Марка: {Marc}, Год: {Vipusk}, Пробег: {Probeg}");
    }
    public bool IsOld()
    {
        if ((2025-Vipusk) >= 10)
        {
            return true;
        }
        return false;
    }
}
