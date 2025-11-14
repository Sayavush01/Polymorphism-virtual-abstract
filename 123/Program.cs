
namespace _123
{
    namespace _123
    {
        public class Doctor
        {
            public string FullName { get; set; }
            public int Age { get; set; }
            public string Email { get; set; }
            public string Address { get; set; }

            public Doctor(string fullName, int age, string email, string address)
            {
                FullName = fullName;
                Age = age;
                Email = email;
                Address = address;
            }

            public void ShowInfo()
            {
                System.Console.WriteLine("FullName: " + FullName + ", Age: " + Age +
                                         ", Email: " + Email + ", Address: " + Address);
            }
        }
    }
}