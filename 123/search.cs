using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace _123
{
    using System;

    namespace _123
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                DoctorService service = new DoctorService();

                Console.WriteLine("=== All Doctors ===");
                service.GetAll();

                Console.WriteLine("\n=== Search by full name ===");
                Console.Write("Enter doctor's full name: ");
                string name = Console.ReadLine();
                service.SearchByFullName(name);

                Console.WriteLine("\n=== Sort by Age ===");
                service.SortByAge();

                Console.WriteLine("\n=== Average Age ===");
                service.GetAverageByAge();

                Console.ReadLine();
            }
        }
    }
}