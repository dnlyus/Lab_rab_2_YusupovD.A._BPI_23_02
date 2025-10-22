using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_2_YusupovD.A._BPI_23_02_zero2
{
    internal class Task1Calculation : Calculation
    {
        private double a;
        private double f;

        public double A { get => a; set => a = value; }
        public double F { get => f; set => f = value; }

        public Task1Calculation(double a, double f)
        {
            A = a;
            F = f;
        }

        public override double Calculate()
        {
            Result = Math.Sin(F * A);
            return Result;
        }
    }
}
