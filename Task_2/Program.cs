using System.Text.Json;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Student> students = new List<Student>();
            students.Add(new Student("John Dout", 12, 98));
            students.Add(new Student("John a", 142, 21));
            students.Add(new Student("John b", 123, 61));
            students.Add(new Student("John c", 51, 66));
            students.Add(new Student("John d", 31, 31));

            foreach (var student in students)
            {
                Console.WriteLine(student.ToString());
            }

            var json = JsonSerializer.Serialize(students);
            File.WriteAllText("students.json", json);

            var json2 = File.ReadAllText("students.json");
            var list = JsonSerializer.Deserialize<List<Student>>(json2);

            foreach(var student in list)
            {
                Console.WriteLine(student.ToString());
            }


        }
    }
}
