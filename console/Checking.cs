using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace console
{
    class Checking
    {
        static void Main()
        {
            Student st = new Student("Abbas", "Quliyev", 20, 80);

            Console.WriteLine(st.Name);
            Console.WriteLine(st.Surname);
            Console.WriteLine(st.Age);
            Console.WriteLine(st.Point);
        }
    }
}
