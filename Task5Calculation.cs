using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_2_YusupovD.A._BPI_23_02_zero2
{
    internal class Task5Calculation : Calculation
    {
        private double x;
        private double n;
        public double X { get => x; set => x = value; }
        public double N { get => n; set => n = value; }
        public double K { get; set; }


        public Task5Calculation(double x, int n, int k)
        {
            X = x;
            N = n;
            K = k;
        }

        public override double Calculate()
        {
            double Z = 0;
            for (int i = 1; i <= N; i++)
            {
                for (int j = 1; j <= K; j++)
                {
                    Z += (Math.Cos(Math.Pow(X, j)) + j) / (i * j);
                }
            }
            Result = Z;
            return Result;
        }
    }
}
