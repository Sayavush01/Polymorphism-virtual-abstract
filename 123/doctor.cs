using _123;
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
        public class DoctorService
        {
            private Doctor[] doctors;

            public DoctorService()
            {
                doctors = new Doctor[]
                {
                new Doctor("Sayavush Gurbanov", 18, "gurbanov.seeyavush@example.com", "Baku"),
                new Doctor("Kamal Zeeynalli", 16, "kamal.zeynalli@example.com", "London"),
                new Doctor("Magomed Ismailzade", 19, "maga.ismailov@example.com", "New York")
                };
            }

            public void GetAll()
            {
                for (int i = 0; i < doctors.Length; i++)
                {
                    doctors[i].ShowInfo();
                }
            }

            public void SearchByFullName(string fullName)
            {
                bool found = false;

                for (int i = 0; i < doctors.Length; i++)
                {
                    if (doctors[i].FullName.ToLower() == fullName.ToLower())
                    {
                        doctors[i].ShowInfo();
                        found = true;
                    }
                }

                if (!found)
                {
                    Console.WriteLine("Doctor not found!");
                }
            }

            public void SortByAge()
            {
                for (int i = 0; i < doctors.Length - 1; i++)
                {
                    for (int j = i + 1; j < doctors.Length; j++)
                    {
                        if (doctors[i].Age > doctors[j].Age)
                        {
                            Doctor temp = doctors[i];
                            doctors[i] = doctors[j];
                            doctors[j] = temp;
                        }
                    }
                }

                Console.WriteLine("\n=== Doctors sorted by age ===");
                GetAll();
            }

            public void GetAverageByAge()
            {
                int sum = 0;

                for (int i = 0; i < doctors.Length; i++)
                {
                    sum = sum + doctors[i].Age;
                }

                int average = sum / doctors.Length;

                Console.WriteLine("Average age of doctors: " + average);
            }
        }
    }
}