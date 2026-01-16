namespace HRLib
{
    public abstract class Employee
    {
		private string name;

		public string Name
		{
			get { return name; }
			set { name = value; }
		}

		private string address;

		public string Address
		{
			get { return address; }
			set { address = value; }
		}

		private int empNo;

		public int EmpNo
		{
			get { return empNo; }
			set { empNo = value; }
		}
		static int counter = 100;


		public Employee()
		{
			Name = "Laksho Pyari";
			Address = "Tilak Nagar Auraiya";
			EmpNo += counter;
			counter++;
		}

        public Employee(string name,string address):this()
        {
            Name = name;
            Address = address;
        }

		public abstract double CalculateSalary();

        public override string ToString()
        {
			return $"EmpNo: {EmpNo} Name: {Name} Address: {Address}";
        }


    }
}
