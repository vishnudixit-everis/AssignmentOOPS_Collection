using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class Trainee : Employee
    {
		private int noOfDays;

		public int NoOfDays
		{
			get { return noOfDays; }
			set { noOfDays = value; }
		}

		private double ratePerDay;

		public double RatePerDay
		{
			get { return ratePerDay; }
			set { ratePerDay = value; }
		}

		public Trainee() : base()
		{
			NoOfDays = 5;
			ratePerDay = 0.2;
		}

		public Trainee(int noOfDays, double ratePerDay, string name, string add) : base(name, add)
		{ 
			NoOfDays = noOfDays;
			RatePerDay = ratePerDay;
		}
		double netSal;
        public sealed override double CalculateSalary()
        {
            netSal= NoOfDays * RatePerDay;
			return netSal;
        }

        public override string ToString()
        {
            return base.ToString() + $" NoOfDays: {NoOfDays}  ratePerDay: {RatePerDay} Salary: {netSal}";
        }
	}
}
