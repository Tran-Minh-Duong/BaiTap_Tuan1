using System;

class PTBac1
{
    protected double a, b;

    public PTBac1(double a, double b)
    {
        this.a = a;
        this.b = b;
    }

    public virtual void Giai()
    {
        if (a == 0)
        {
            if (b == 0)
                Console.WriteLine("Phương trình vô số nghiệm");
            else
                Console.WriteLine("Phương trình vô nghiệm");
        }
        else
        {
            double x = -b / a;
            Console.WriteLine("Nghiệm của phương trình: x = " + x);
        }
    }
}
