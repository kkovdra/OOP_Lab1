using System;

namespace Lab1
{
    class QuadraticEquation
    {
        private double a_ = 1;
        private double b_;
        private double c_;

        public double a
        {
            get { return a_; }
            set { a_ = value; }
        }

        public double b
        {
            get { return b_; }
            set { b_ = value; }
        }

        public double c
        {
            get { return c_; }
            set { c_ = value; }
        }

        public double D
        {
            get { return b_ * b_ - 4 * a_ * c_; }
        }

        public QuadraticEquation()
        {
        }

        public QuadraticEquation(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public double this[int i]
        {
            get
            {
                if (IsLinear())
                {
                    if (i == 1 && b_ != 0)
                    {
                        if (c_ == 0) return 0;
                        return -c_ / b_;
                    }
                    return 0;
                }
                if (HasRoots())
                {
                    if (i == 1) return (-b_ - Math.Sqrt(D)) / (2 * a_);
                    if (i == 2) return (-b_ + Math.Sqrt(D)) / (2 * a_);
                }
                return 0;
            }
        }

        public bool IsLinear()
        {
            return a_ == 0;
        }

        public bool HasRoots()
        {
            if (IsLinear())
                return b_ != 0 || c_ == 0;
            return D >= 0;
        }

        public void Input()
        {
            Console.Write("a = ");
            a = double.Parse(Console.ReadLine());
            Console.Write("b = ");
            b = double.Parse(Console.ReadLine());
            Console.Write("c = ");
            c = double.Parse(Console.ReadLine());
        }

        public void Output()
        {
            if (IsLinear())
            {
                Console.WriteLine("a = 0, тому рівняння не квадратне, а лінійне: " + b_ + "x + " + c_ + " = 0");
                if (b_ != 0)
                    Console.WriteLine("x = " + this[1]);
                else if (c_ == 0)
                    Console.WriteLine("Розв'язків безліч (x - будь-яке число)");
                else
                    Console.WriteLine("Розв'язків немає");
                return;
            }

            Console.WriteLine("Рівняння: " + a_ + "x^2 + " + b_ + "x + " + c_ + " = 0");
            Console.WriteLine("D = " + D);
            if (D > 0)
            {
                Console.WriteLine("x1 = " + this[1]);
                Console.WriteLine("x2 = " + this[2]);
            }
            else if (D == 0)
            {
                Console.WriteLine("x1 = x2 = " + this[1]);
            }
            else
            {
                Console.WriteLine("Розв'язків немає");
            }
        }
    }
}