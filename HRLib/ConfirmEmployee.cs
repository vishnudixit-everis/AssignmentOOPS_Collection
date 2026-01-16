using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HRLib
{
    public class ConfirmEmployee : Employee
    {
		private int basic;

		public int Basic
		{
			get { return basic; }
			set {
				if (value < 5000)
				{
					throw new BasicException("Basic is less than 5000\n");
				}
				basic = value;
			}
		}

		private string designation;

		public string Designation
		{
			get { return designation; }
			set { designation = value; }
		}

		public ConfirmEmployee() : base() 
		{
			Basic = 5000;
			Designation = "Manager";
		}

		public ConfirmEmployee(int basic, string designation,string name,string add) : base(name,add)
		{
			Basic = this.basic;
			Designation = this.designation;
		}

		double hra, conv, pf, netSal;
        public sealed override double CalculateSalary()
        {
			if (Basic >= 30000)
			{
				hra += 0.3 * Basic;
                conv += 0.3 * Basic;
                pf += 0.1 * Basic;


            }
            else if (Basic >= 20000)
            {
                hra += 0.2 * Basic;
                conv += 0.2 * Basic;
                pf += 0.1 * Basic;


            }
            else
            {
                hra += 0.1 * Basic;
                conv += 0.1 * Basic;
                pf += 0.1 * Basic;

            }
			netSal = Basic + hra + conv - pf;
			return netSal;
        }
		public override string ToString()
		{
			return base.ToString()+ $"  Basic: {Basic}  Designation: {Designation}  Salary: {netSal}";
		}

	}
}
