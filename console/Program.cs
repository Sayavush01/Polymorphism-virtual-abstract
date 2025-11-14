using System.Xml.Linq;

namespace console
{
    public class Person
    {
        public string Name;
        public string Surname;
        public int Age;

        public Person(string name, string surname, int age)
        {
            if (!CheckName(name) || !CheckSurname(surname) || !CheckAge(age))
            {
                return;
            }
            Name = name;
            Surname = surname;
            Age = age;
        }


        private bool CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name is required!");
                return false;
            }
            if (name.Length < 3 || name.Length > 30)
            {
                return false;
            }

            if (name[0] < 'A' || name[0] > 'Z')
            {
                Console.WriteLine("Name must start with a capital letter!");
                return false;
            }
            return true;
        }
        private bool CheckSurname(string surname)
        {
            if (string.IsNullOrWhiteSpace(surname))
            {
                Console.WriteLine("Surname is required!");
                return false;
            }
            if (surname.Length < 3 || surname.Length > 30)
            {
                return false;
            }

            if (surname[0] < 'A' || surname[0] > 'Z')
            {
                Console.WriteLine("Surname must start with a capital letter!");
                return false;
            }
            return true;
        }
        private bool CheckAge(int age)
        {
            if (age < 0)
            {
                Console.WriteLine("Invalid Age");
                return false;   
            }

            return true;
        }



    }
}

