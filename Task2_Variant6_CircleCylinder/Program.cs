using System;
using System.Text;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            TCircle c1 = new TCircle();
            TCircle c2 = new TCircle(3);
            TCircle c3 = new TCircle(c2);
            Console.WriteLine(c1);
            Console.WriteLine(c2);
            Console.WriteLine(c3);
            Console.WriteLine();

            c2.Output();
            Console.WriteLine();

            Console.WriteLine("Порівняння c1 і c2: " + c1.Compare(c2));
            Console.WriteLine("Порівняння c2 і c3: " + c2.Compare(c3));
            Console.WriteLine("c1 + c2 = " + (c1 + c2));
            Console.WriteLine("c2 - c1 = " + (c2 - c1));
            Console.WriteLine("c2 * 2 = " + (c2 * 2));
            Console.WriteLine("2 * c2 = " + (2 * c2));
            Console.WriteLine();

            Console.WriteLine("Введіть радіус кола:");
            TCircle c4 = new TCircle();
            c4.Input();
            c4.Output();
            Console.WriteLine();

            TCylinder z1 = new TCylinder();
            TCylinder z2 = new TCylinder(2, 5);
            TCylinder z3 = new TCylinder(z2);
            Console.WriteLine(z1);
            Console.WriteLine(z2);
            Console.WriteLine(z3);
            Console.WriteLine();

            z2.Output();
            Console.WriteLine();

            Console.WriteLine("Порівняння z1 і z2: " + z1.Compare(z2));
            Console.WriteLine("z1 + z2 = " + (z1 + z2));
            Console.WriteLine("z2 - z1 = " + (z2 - z1));
            Console.WriteLine("z2 * 2 = " + (z2 * 2));
            Console.WriteLine("2 * z2 = " + (2 * z2));
            Console.WriteLine();

            Console.WriteLine("Введіть радіус і висоту циліндра:");
            TCylinder z4 = new TCylinder();
            z4.Input();
            z4.Output();

            Console.ReadKey();
        }
    }
}
