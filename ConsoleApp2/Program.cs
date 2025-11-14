using System;

namespace ConsoleApp2
{
    public class User
    {
        private string _username;
        private int _age;
        private string _password;

        public string Username
        {
            get { return _username; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Username cannot be empty!");
                    return;
                }
                _username = value;
            }
        }

        public int Age
        {
            get { return _age; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Age cannot be negative!");
                    return;
                }
                _age = value;
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("password cannot be empty");
                    return;
                }

                if (value.Length < 8)
                {
                    Console.WriteLine("password must be at least 8 characters long");
                    return;
                }

                if (!HasUppercase(value))
                {
                    Console.WriteLine("Password must contain at least one uppercase letter");
                    return;
                }

                if (!HasDigit(value))
                {
                    Console.WriteLine("Password must contain at least one digit!");
                    return;
                }

                _password = value;
            }
        }
        private bool HasUppercase(string text)
        {
            foreach (char c in text)
                if (char.IsUpper(c)) return true;
            return false;
        }

        private bool HasDigit(string text)
        {
            foreach (char c in text)
                if (char.IsDigit(c)) return true;
            return false;
        }
        public User(string username, string password, int age)
        {
            Username = username;
            Password = password;
            Age = age;         
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter username: ");
            string username = Console.ReadLine();

            Console.Write("Enter age: ");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter password: ");
            string password = Console.ReadLine();

            User user = new User(username, password, age);

            Console.WriteLine("\nUser created successfully!");
            Console.WriteLine("Username: " + user.Username + ", Age: " + user.Age);
        }
    }
}
