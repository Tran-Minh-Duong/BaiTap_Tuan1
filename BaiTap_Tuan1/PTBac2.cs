using System;

class PTBac2 : PTBac1
{
    private double c;

    public PTBac2(double a, double b, double c) : base(a, b)
    {
        this.c = c;
    }

    public override void Giai()
    {
        if (a == 0)
        {
            base.Giai();
            return;
        }

        double delta = b * b - 4 * a * c;

        if (delta < 0)
            Console.WriteLine("Phương trình vô nghiệm thực");
        else if (delta == 0)
        {
            double x = -b / (2 * a);
            Console.WriteLine("Phương trình có nghiệm kép: x = " + x);
        }
        else
        {
            double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b - Math.Sqrt(delta)) / (2 * a);
            Console.WriteLine("Phương trình có 2 nghiệm phân biệt:");
            Console.WriteLine("x1 = " + x1);
            Console.WriteLine("x2 = " + x2);
        }
    }
}
