using HRLib;
namespace HRAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConfirmEmployee cnfempl=new ConfirmEmployee();
            cnfempl.CalculateSalary();
            Console.WriteLine(cnfempl);

            try
            {
                ConfirmEmployee cnfemp2 = new ConfirmEmployee(2000, "Jr.Manager", "Zoyaa", "Baner pune");
                cnfemp2.CalculateSalary();
                Console.WriteLine(cnfemp2);
            }
            catch (BasicException ex)
            {
                Console.Write(ex.Message);
            }

            Trainee trainee = new Trainee();
            trainee.CalculateSalary();
            Console.WriteLine(trainee);

            Trainee trainee2 = new Trainee(10,7.5,"Bhavik","Nagpur");
            trainee2.CalculateSalary();
            Console.WriteLine(trainee2);
        }
    }
}
