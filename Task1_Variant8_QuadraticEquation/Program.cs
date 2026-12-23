using System;
using System.Text;

namespace Lab1
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            QuadraticEquation e1 = new QuadraticEquation(1, -3, 2);
            e1.Output();
            Console.WriteLine();

            QuadraticEquation e2 = new QuadraticEquation(1, -4, 4);
            e2.Output();
            Console.WriteLine();

            QuadraticEquation e3 = new QuadraticEquation(1, 2, 5);
            e3.Output();
            Console.WriteLine();

            Console.WriteLine("e1[1] = " + e1[1]);
            Console.WriteLine("e1[2] = " + e1[2]);
            Console.WriteLine("Чи є розв'язки у e3: " + e3.HasRoots());
            Console.WriteLine();

            e1.c = 10;
            Console.WriteLine("Після зміни c:");
            e1.Output();
            Console.WriteLine();

            QuadraticEquation e5 = new QuadraticEquation(0, 2, -6);
            e5.Output();
            Console.WriteLine("Чи лінійне e5: " + e5.IsLinear());
            Console.WriteLine();

            QuadraticEquation e6 = new QuadraticEquation(0, 0, 5);
            e6.Output();
            Console.WriteLine();

            QuadraticEquation e4 = new QuadraticEquation();
            Console.WriteLine("Введіть коефіцієнти рівняння:");
            e4.Input();
            e4.Output();

            Console.ReadKey();
        }
    }
}
