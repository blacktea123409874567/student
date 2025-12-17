using System.Security.Cryptography.X509Certificates;
namespace student 
{
    class Program
    {
        static void Main()
        {
            List<Student> students = new List<Student>
            {
                new Student
                {
                    Name = "Oleg",
                    Age = default,
                    GPA = 3.6
                },
                new Student
                {
                    Name = "Sania",
                    Age = 18,
                    GPA = 4.6
                },
                new Student
                {
                    Name = "marinad",
                    Age = 18,
                    GPA = 4.3
                },
                new Student
                {
                    Name = "brrbrrpatapin",
                    Age = 18,
                    GPA = 1.3
                }
            };
            if (students.Any(x => (int)x.GPA == 5))
            {
                Console.WriteLine("yes");
            }
            if (students.All(x => (int)x.Age > 17))
            {
                Console.WriteLine("da");
            }



        }
    } 
}