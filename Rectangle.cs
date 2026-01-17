namespace C_EXAM2;

public class Rectangle
{
    public int Shirina {get;set;}
    public int Visota {get;set;}

    public Rectangle(int a, int b)
    {
        Shirina=a;
        Visota=b;
    }

    public int GetArea()
    {
        return Shirina*Visota;
    }

    public int GetAPerimeter()
    {
        return 2*(Shirina+Visota);
    }

    public bool IsSquare()
    {
        if (Shirina == Visota)
        {
            return true;
        }
        return false;
    }
}
