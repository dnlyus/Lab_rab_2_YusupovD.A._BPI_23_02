using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab_2_YusupovD.A._BPI_23_02_zero2
{
    public abstract class Calculation
    {
        private double _result;
        public double Result
        {
            get { return _result; }
            set { _result = value; }
        }

        public abstract double Calculate();

    }
}
