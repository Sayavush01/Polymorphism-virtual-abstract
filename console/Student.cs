namespace console
{
    public class Student : Person
    {
        public int Point;

        public Student(string name, string surname, int age, int point)
            : base(name, surname, age)
        {
            if (!CheckPoint(point))
            {
                Console.WriteLine("Point must be between 0 and 100!");
                return;
            }

            Point = point;
        }

        private bool CheckPoint(int point)
        {
            return point >= 0 && point <= 100;

        }
      

    }
}
