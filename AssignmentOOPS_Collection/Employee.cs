namespace AssignmentOOPS_Collection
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

		public Employee()
		{
			Name = "Laksho";
			Address = "Kanpur";
		}

		public Employee(string nam,string add)
		{
			Name = nam;
			Address = add;
		}

		public abstract double CalculateSalary();

	}
}
