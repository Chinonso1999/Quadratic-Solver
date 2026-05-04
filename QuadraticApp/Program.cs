using System;

namespace QuadraticApp
{
    public class QuadraticSolver
    {
        public static double[] Solve(double a, double b, double c)
        {
            double delta = b * b - 4 * a * c;

            if (delta < 0)
                return new double[0];

            if (delta == 0)
                return new double[] { -b / (2 * a) };

            double x1 = (-b - Math.Sqrt(delta)) / (2 * a);
            double x2 = (-b + Math.Sqrt(delta)) / (2 * a);

            return new double[] { x1, x2 };
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Quadratic Solver");
        }
    }
}